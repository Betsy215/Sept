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

-- [P7] Is the game getting better? Every new player since 28 October 2026 (the first day with data), one row: what they did in their first
--      48 hours and whether they opened the game again within 7 days. Group by half month outside; players of the last 2 (7) days still grow.
with f as (select USER_ID u, min(EVENT_TIMESTAMP) t0, min_by(CLIENT_VERSION,EVENT_TIMESTAMP) v, count_if(EVENT_NAME='newPlayer') np from EVENTS
           where EVENT_DATE >= '2026-10-01' and left(USER_ID,6) not in EXCLUDED group by 1),
e as (select e.USER_ID u, e.USER_COUNTRY c, e.EVENT_NAME n, e.EVENT_TIMESTAMP t, e.EVENT_JSON:day::int day, f.t0,
             datediff('second', lag(e.EVENT_TIMESTAMP) over (partition by e.USER_ID order by e.EVENT_TIMESTAMP), e.EVENT_TIMESTAMP) gap
      from EVENTS e join f on f.u = e.USER_ID where e.EVENT_DATE >= '2026-10-01'),
p as (select u, max(c) c, count_if(n='tutorialFinished') tut, count(distinct iff(n='dayFinished',day,null)) days, sum(iff(gap<180,gap,0))/60 mins,
             count_if(n='adWatched') ads, count_if(n='shopPurchase') buys from e where t < dateadd('hour',48,t0) group by 1),
b as (select u, max(iff(t::date = dateadd('day',1,t0::date),1,0)) nextday, max(iff(t::date > t0::date and t < dateadd('day',7,t0),1,0)) week from e group by 1)
select left(f.u,6) id, to_char(f.t0,'YYYY-MM-DD') d, f.v, f.np, p.c, p.tut, p.days, round(p.mins,1) mins, p.ads, p.buys, b.nextday, b.week
from f join p on p.u = f.u join b on b.u = f.u where f.np > 0 order by 2,1;

-- [P6] The ad events one by one (to explain a difference with Unity Ads' report in check C4). No device excluded.
select to_char(EVENT_TIMESTAMP,'MM-DD HH24:MI:SS') t, left(USER_ID,6) id, USER_COUNTRY c, CLIENT_VERSION v, EVENT_NAME n,
       coalesce(EVENT_JSON:adType::string,'') ad, coalesce(EVENT_JSON:placement::string, EVENT_JSON:place::string, '') place,
       coalesce(EVENT_JSON:result::string,'') result, coalesce(EVENT_JSON:day::string,'') day
from EVENTS where EVENT_DATE >= ':FROM' and EVENT_NAME in ('adWatched','adSlot','adProblem','adsStarted','gameStarted','dayStarted','dayFinished','shopPurchase')
order by USER_ID, EVENT_TIMESTAMP, EVENT_JSON:eventID::int limit 400;

-- [P8] The tutorial line by line, all new players of the period: who saw the line, for whom it was the last one (tutorial never finished, no day
--      started), and how long the line stands until the next one (median and the slowest tenth, in seconds). iPad and iPhone apart (31 December 2026).
with np as (select USER_ID u, min(EVENT_TIMESTAMP) t0, max(iff(EVENT_JSON:deviceModel::string ilike 'iPad%', 'iPad', 'iPhone')) dev
            from EVENTS where EVENT_NAME = 'newPlayer' and EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED group by 1),
d as (select np.u, count_if(e.EVENT_NAME in ('tutorialFinished','dayStarted')) done from np join EVENTS e on e.USER_ID = np.u and e.EVENT_DATE >= ':FROM' group by 1),
s as (select np.u, np.dev, d.done, e.EVENT_JSON:stepNumber::int n, replace(e.EVENT_JSON:stepText::string, chr(10), ' ') txt, e.EVENT_NAME nm, e.EVENT_TIMESTAMP t,
             lead(e.EVENT_TIMESTAMP) over (partition by np.u order by e.EVENT_TIMESTAMP, e.EVENT_JSON:eventID::int) nx,
             lead(e.EVENT_NAME) over (partition by np.u order by e.EVENT_TIMESTAMP, e.EVENT_JSON:eventID::int) nxn
      from np join d on d.u = np.u join EVENTS e on e.USER_ID = np.u and e.EVENT_DATE >= ':FROM' and e.EVENT_NAME in ('tutorialStep','tutorialFinished'))
select round(avg(n),1) step, txt, count(distinct u) saw, count(distinct iff(dev='iPad',u,null)) saw_ipad,
       count(distinct iff(nx is null and done = 0, u, null)) left_here, count(distinct iff(nx is null and done = 0 and dev='iPad', u, null)) left_ipad,
       round(median(datediff('millisecond', t, nx))/1000,1) sec, round(percentile_cont(0.9) within group (order by datediff('millisecond', t, nx))/1000,1) sec90
from s where nm = 'tutorialStep' group by txt having count(distinct u) > 1 order by 1;

-- [P9] The players who left in the tutorial, one row each: the last line, how long they had been there, and whether they opened the game again.
with np as (select USER_ID u, min(EVENT_TIMESTAMP) t0, max(USER_COUNTRY) c, max(CLIENT_VERSION) v, max(iff(EVENT_JSON:deviceModel::string ilike 'iPad%', 'iPad', 'iPhone')) dev
            from EVENTS where EVENT_NAME = 'newPlayer' and EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED group by 1)
select to_char(min(np.t0),'MM-DD HH24:MI') t, left(np.u,6) id, max(np.c) c, max(np.v) v, max(np.dev) dev, max(iff(e.EVENT_NAME='tutorialStep', e.EVENT_JSON:stepNumber::int, null)) step,
       replace(max_by(iff(e.EVENT_NAME='tutorialStep', e.EVENT_JSON:stepText::string, null), iff(e.EVENT_NAME='tutorialStep', e.EVENT_TIMESTAMP, null)), chr(10), ' ') line,
       datediff('second', min(np.t0), max(iff(e.EVENT_NAME='tutorialStep', e.EVENT_TIMESTAMP, null))) sec_line,
       datediff('second', min(np.t0), max(iff(e.EVENT_NAME='gameEnded', e.EVENT_TIMESTAMP, null))) sec_end, count_if(e.EVENT_NAME='gameStarted') launches
from np join EVENTS e on e.USER_ID = np.u and e.EVENT_DATE >= ':FROM' group by np.u having count_if(e.EVENT_NAME in ('tutorialFinished','dayStarted')) = 0 order by 1;

-- [L1] Which language is the phone in, by country: new players since 28 October 2026, and how far they got (31 December 2026).
--      The language stands only in gameStarted (userLocale, e.g. vi_ZZ).
with np as (select USER_ID u, max(USER_COUNTRY) c, max(EVENT_JSON:userLocale::string) loc, min(EVENT_TIMESTAMP) t0 from EVENTS
            where EVENT_DATE >= '2026-10-28' and left(USER_ID,6) not in EXCLUDED group by 1 having count_if(EVENT_NAME='newPlayer') > 0),
p as (select np.u, np.c, np.loc, np.t0, max(iff(e.EVENT_NAME in ('tutorialFinished','dayStarted'),1,0)) tut, max(iff(e.EVENT_NAME='dayFinished',1,0)) d1,
             count(distinct iff(e.EVENT_NAME='dayFinished', e.EVENT_JSON:day::int, null)) days
      from np join EVENTS e on e.USER_ID = np.u and e.EVENT_DATE >= '2026-10-28' group by 1,2,3,4)
select loc, c, count(*) n, sum(tut) tutorial, sum(d1) day1, sum(iff(days>=3,1,0)) three_days, sum(iff(t0>='2026-12-01',1,0)) n_dec from p group by 1,2 order by 3 desc, 1;
