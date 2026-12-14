-- The period queries of the scheduled analysis (Docs/analysis.md, "The schedule"). Snowflake SQL for Unity's SQL Data
-- Explorer, table EVENTS. Build with: python3 build_checks.py period.sql <first day> [P1 P2 ...] > run_period.js
-- :FROM = first UTC day ('YYYY-MM-DD'). EXCLUDED = the owner's, the editor's and Apple's devices.
-- Days in the game: 0 = the tutorial day, 1 = day 1. adType 'interstitial' = the ad between days; any other = an ad
-- the player chose (coin video, daily treat).

-- [P1] The game per UTC day: players, new players, launches, days started and finished, ads watched to the end.
select EVENT_DATE d, count(distinct USER_ID) players, count_if(EVENT_NAME='newPlayer') new_players,
       count_if(EVENT_NAME='gameStarted') launches, count_if(EVENT_NAME='dayStarted') day_starts,
       count_if(EVENT_NAME='dayFinished') day_ends,
       count_if(EVENT_NAME='adWatched' and EVENT_JSON:adType::string = 'interstitial') ads_between,
       count_if(EVENT_NAME='adWatched' and EVENT_JSON:adType::string <> 'interstitial') ads_chosen,
       listagg(distinct CLIENT_VERSION, ',') vers
from EVENTS where EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED group by 1 order by 1;

-- [P2] New players by the UTC day they started: how far they ever got, and who came back.
--      Recent days still grow for a few days.
with np as (select USER_ID u, min(EVENT_DATE) d from EVENTS
            where EVENT_NAME='newPlayer' and EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED group by 1),
a as (select USER_ID u, max(iff(EVENT_NAME='dayFinished', EVENT_JSON:day::int, null)) done,
             max(iff(EVENT_NAME='dayStarted', EVENT_JSON:day::int, null)) started, count(distinct EVENT_DATE) days_active
      from EVENTS where EVENT_DATE >= ':FROM' group by 1),
nx as (select distinct e.USER_ID u from EVENTS e join np on np.u = e.USER_ID where e.EVENT_DATE = dateadd('day', 1, np.d))
select np.d, count(*) new_players, count_if(a.done >= 1) day1, count_if(a.done >= 2) day2, count_if(a.done >= 3) day3,
       count_if(a.started >= 4) reached4, count_if(nx.u is not null) back_next_day, count_if(a.days_active > 1) back_any_day
from np left join a on a.u = np.u left join nx on nx.u = np.u group by 1 order by 1;

-- [P3] Where new players stop, by the version they started on (table 3.4 of the record; use 2026-11-27 as :FROM).
with np as (select USER_ID u, min_by(CLIENT_VERSION, EVENT_TIMESTAMP) v from EVENTS
            where EVENT_NAME='newPlayer' and EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED group by 1),
a as (select USER_ID u, max(iff(EVENT_NAME='dayFinished', EVENT_JSON:day::int, null)) done,
             max(iff(EVENT_NAME='dayStarted', EVENT_JSON:day::int, null)) started,
             count_if(EVENT_NAME='tutorialStep') tsteps, count_if(EVENT_NAME='tutorialFinished') tdone,
             count(distinct EVENT_DATE) days_active
      from EVENTS where EVENT_DATE >= ':FROM' group by 1)
select np.v, count(*) new_players,
       count_if(a.tsteps = 0 and a.tdone = 0 and coalesce(a.started,0) < 1) opened_only,
       count_if(a.tsteps > 0 and a.tdone = 0 and coalesce(a.started,0) < 1) left_in_tutorial,
       count_if(a.tdone > 0 and coalesce(a.started,0) < 1) tutorial_no_day,
       count_if(a.started >= 1 and coalesce(a.done,0) < 1) day1_not_finished,
       count_if(a.done >= 1) day1, count_if(a.done >= 2) day2, count_if(a.done >= 3) day3,
       count_if(a.started >= 4) reached4, count_if(a.days_active > 1) back_other_day
from np join a on a.u = np.u group by 1 order by 1;

-- [P4] Players on day 4 or later per UTC day (the only ones the ad between days can reach since 2026.12.07), the
--      days they started, their countries, and the ads watched to the end (table 3.5 of the record).
with e as (select EVENT_DATE d, USER_ID u, USER_COUNTRY c, EVENT_NAME n, EVENT_JSON:day::int day, EVENT_JSON:adType::string a
           from EVENTS where EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED),
p as (select d, u, max(c) c, max(iff(n='dayStarted', day, null)) mx, count_if(n='dayStarted' and day >= 4) starts4 from e group by 1,2),
g as (select d, count(distinct u) players, count_if(mx >= 4) on4, sum(starts4) starts4,
             listagg(distinct iff(mx >= 4, c, null), ',') countries from p group by 1),
x as (select d, count_if(n='adWatched' and a = 'interstitial') ads_between, count_if(n='adWatched' and a <> 'interstitial') ads_chosen
      from e group by 1)
select g.d, g.players, g.on4, g.starts4, g.countries, x.ads_between, x.ads_chosen from g join x on x.d = g.d order by 1;

-- [P5] Every player of every day: who they are and what they did (first six characters of the id).
select EVENT_DATE d, left(USER_ID,6) id, max(USER_COUNTRY) c, max(CLIENT_VERSION) v, count_if(EVENT_NAME='newPlayer') newp,
       count_if(EVENT_NAME='gameStarted') launches, max(iff(EVENT_NAME='tutorialStep', EVENT_JSON:stepNumber::int, null)) last_step,
       count_if(EVENT_NAME='tutorialFinished') tut_done, count_if(EVENT_NAME='dayStarted') starts,
       min(iff(EVENT_NAME='dayStarted', EVENT_JSON:day::int, null)) minday,
       max(iff(EVENT_NAME='dayStarted', EVENT_JSON:day::int, null)) maxstart,
       max(iff(EVENT_NAME='dayFinished', EVENT_JSON:day::int, null)) maxdone,
       count_if(EVENT_NAME='adWatched' and EVENT_JSON:adType::string = 'interstitial') ads_between,
       count_if(EVENT_NAME='adWatched' and EVENT_JSON:adType::string <> 'interstitial') ads_chosen,
       count_if(EVENT_NAME='shopPurchase') buys,
       to_char(min(EVENT_TIMESTAMP),'HH24:MI') first, to_char(max(EVENT_TIMESTAMP),'HH24:MI') last,
       max(datediff('minute', EVENT_TIMESTAMP, try_to_timestamp(EVENT_JSON:collectInsertedTimestamp::string))) maxlag
from EVENTS where EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED group by 1,2 order by 1, min(EVENT_TIMESTAMP);

-- [P6] The ad events one by one (to explain a difference with Unity Ads' report in check C4). No device excluded.
select to_char(EVENT_TIMESTAMP,'MM-DD HH24:MI:SS') t, left(USER_ID,6) id, USER_COUNTRY c, CLIENT_VERSION v, EVENT_NAME n,
       coalesce(EVENT_JSON:adType::string,'') ad, coalesce(EVENT_JSON:placement::string, EVENT_JSON:place::string, '') place,
       coalesce(EVENT_JSON:result::string,'') result, coalesce(EVENT_JSON:day::string,'') day
from EVENTS where EVENT_DATE >= ':FROM' and EVENT_NAME in ('adWatched','adSlot','adProblem','adsStarted','gameStarted','dayStarted','dayFinished','shopPurchase')
order by USER_ID, EVENT_TIMESTAMP, EVENT_JSON:eventID::int limit 400;
