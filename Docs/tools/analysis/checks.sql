-- The analysis checks (Docs/analysis.md). Snowflake SQL for Unity's SQL Data Explorer, table EVENTS.
-- Replace :FROM (first day, 'YYYY-MM-DD') in each query. EXCLUDED = the owner's, the editor's and Apple's devices.
-- EXCLUDED: ('ec14c6','85d598','4cc8b6','a443a7','a481a5','780d66','9610b1','01811e','bd097a','aec58c','1ba4a8','22aefd','fe6f72','e8ab9e','2d36a3','fa1887','992c11','3f7b38')

-- [C1] Ad chances against ads shown, per player. A row here = a player who played ad-eligible days and saw
--      fewer than half the ads. `why` gives the reason the data can prove.
--      Builds with adSlot (after 2026.12.09): the game says the reason itself, see [C2]; this query stays for old builds.
--      Rules per version: 2026.11.24 ad from day 3; 2026.11.30 from day 6; 2026.12.07 and later from day 4 or any
--      replay, never on the first day after opening the app. Days: 20 a chapter since 2026.12.28 (1-20, 21-40, 41-60); the
--      numbers of 2026.12.23 to 2026.12.25 (12, 12 and 15 days) are turned into these.
with e as (
  select USER_ID u, left(USER_ID,6) id, USER_COUNTRY c, CLIENT_VERSION v, EVENT_NAME n, EVENT_TIMESTAMP t,
         EVENT_JSON:sessionID::string s, EVENT_JSON:adType::string a,
         EVENT_JSON:day::int + iff(CLIENT_VERSION >= '2026.12.23' and CLIENT_VERSION < '2026.12.28', iff(EVENT_JSON:day::int <= 12, 0, iff(EVENT_JSON:day::int <= 24, 8, 16)), 0) d,
         datediff('minute', EVENT_TIMESTAMP, try_to_timestamp(EVENT_JSON:collectInsertedTimestamp::string)) lag
  from EVENTS
  where EVENT_DATE >= ':FROM' and EVENT_NAME in ('dayStarted','dayFinished','adWatched','adsStarted')
    and left(USER_ID,6) not in EXCLUDED and CLIENT_VERSION like '2026.%' and CLIENT_VERSION >= '2026.11.24'
),
x as (
  select *, coalesce(max(iff(n='dayFinished', d, null)) over (partition by u order by t rows between unbounded preceding and 1 preceding), 0) donemax
  from e where n in ('dayStarted','dayFinished')
),
st as (select *, row_number() over (partition by u, s order by t) k, row_number() over (partition by u, d order by t) nth,
              mod(d - 1, 20) + 1 dc   -- the day in its chapter (right from 2026.12.23 on, the only versions that use it)
       from x where n = 'dayStarted'),
slot as (
  select *, iff(lag > 120, 1, 0) off,
    case when v >= '2026.12.28' then iff(nth > 1 or d <= donemax or (k > 1 and dc in (4,7,10,13,16,19,20)), 1, 0)   -- replays and Restart, before days 4 to 16, and before both star days
         when v >= '2026.12.24' then iff(nth > 1 or d <= donemax or (k > 1 and dc in (4,7,10,13)), 1, 0)   -- replays and Restart, and before days 4, 7, 10, 13 of a chapter
         when v >= '2026.12.23' then iff(nth > 1 or d <= donemax, 1, 0)                                     -- replays and Restart only
         when v > '2026.12.17' then iff(k > 1 and (d >= 2 or d <= donemax), 1, 0)
         when v >= '2026.12.07' then iff(k > 1 and (d >= 4 or d <= donemax), 1, 0)
         when v >= '2026.11.30' then iff(d >= 6, 1, 0)
         else iff(d >= 3, 1, 0) end elig
  from st
),
p as (
  select u, max(id) id, max(c) country, max(v) ver, count(*) days, sum(elig) chances,
         sum(iff(elig = 1 and off = 1, 1, 0)) chances_offline, to_char(min(t),'MM-DD') first, to_char(max(t),'MM-DD') last
  from slot group by u
),
ad as (
  select u, count_if(n = 'adWatched' and a = 'interstitial') shown, count_if(n = 'adWatched' and a <> 'interstitial') rewarded,
         count_if(n = 'adsStarted') ads_started
  from e group by u
)
select p.id, p.country, p.ver, p.days, p.chances, coalesce(ad.shown,0) shown, p.chances_offline,
       p.chances - p.chances_offline - coalesce(ad.shown,0) missed_online, coalesce(ad.rewarded,0) rewarded,
       coalesce(ad.ads_started,0) ads_started, p.first, p.last,
       case when p.chances - p.chances_offline - coalesce(ad.shown,0) <= 0 then 'offline'
            when p.chances_offline > 0 then 'partly offline, partly not ready'
            else 'no ad was ready, or restarts inside 45 s (old build: look at the timeline)' end why
from p left join ad on ad.u = p.u
where p.chances >= 2 and (coalesce(ad.shown,0) < p.chances * 0.5 or p.chances - p.chances_offline - coalesce(ad.shown,0) >= 2)
order by p.chances - coalesce(ad.shown,0) desc;

-- [C2] Builds with adSlot: every ad chance by result and reason. Anything but shown / firstDay / earlyDay / tooSoon /
--      removeAds is lost income: offline, notStarted (reason AD_BLOCKER_DETECTED = an ad blocker), loading,
--      loadFailed (NO_FILL = Unity had no ad for that country), showFailed, noCallback.
select CLIENT_VERSION v, EVENT_JSON:result::string result, EVENT_JSON:reason::string reason, EVENT_JSON:place::string place,
       count(*) chances, count(distinct USER_ID) players, listagg(distinct USER_COUNTRY, ',') countries
from EVENTS
where EVENT_DATE >= ':FROM' and EVENT_NAME = 'adSlot' and left(USER_ID,6) not in EXCLUDED
group by 1,2,3,4 order by 1, 5 desc;

-- [C3] Unity Ads' own refusals (adProblem), and how the start went (adsStarted: tries above 1 = the start needed retries).
select EVENT_NAME, CLIENT_VERSION v, EVENT_JSON:adType::string ad, EVENT_JSON:stage::string stage, EVENT_JSON:reason::string reason,
       EVENT_JSON:online::boolean online, max(EVENT_JSON:tries::int) max_tries, count(*) n, count(distinct USER_ID) players,
       listagg(distinct USER_COUNTRY, ',') countries, max(left(EVENT_JSON:detail::string, 80)) detail
from EVENTS
where EVENT_DATE >= ':FROM' and EVENT_NAME in ('adProblem','adsStarted') and left(USER_ID,6) not in EXCLUDED
group by 1,2,3,4,5,6 order by 1, 8 desc;

-- [C4] Ads the game showed, per UTC day and country, to hold against Unity Ads' own report (impressions, revenue).
--      NO device is excluded here: Unity Ads counts the owner's store build and Apple's reviewers too.
--      `started` = adSlot result shown (builds after 2026.12.09: every ad type, logged when the ad comes up, which is
--      where Unity counts an impression); `ended` = adWatched (all builds, logged when the ad ends).
--      Old builds only have `ended`: 27 November to 11 December 2026 Unity counted 109 impressions against 83 ended,
--      so up to a quarter more at Unity is normal there. With `started`, the two should agree to within one or two a day.
--      More in the game than at Unity = Unity did not count them. Impressions with revenue 0 = a low-paying country.
select EVENT_DATE d, USER_COUNTRY c,
       count_if(EVENT_NAME = 'adSlot' and EVENT_JSON:result::string = 'shown') started,
       count_if(EVENT_NAME = 'adWatched') ended,
       count_if(EVENT_NAME = 'adWatched' and EVENT_JSON:adType::string = 'interstitial') ended_between_days,
       count(distinct USER_ID) players
from EVENTS
where EVENT_DATE >= ':FROM' and EVENT_NAME in ('adWatched','adSlot')
group by 1,2 having count_if(EVENT_NAME = 'adWatched') + count_if(EVENT_NAME = 'adSlot' and EVENT_JSON:result::string = 'shown') > 0
order by 1,2;

-- [C5] Offline play: events that reached Unity more than 2 hours after they happened. Offline days can show no ad
--      and no update card.
with e as (
  select USER_ID, USER_COUNTRY c, CLIENT_VERSION v, EVENT_TIMESTAMP t,
         datediff('minute', EVENT_TIMESTAMP, try_to_timestamp(EVENT_JSON:collectInsertedTimestamp::string)) lag
  from EVENTS where EVENT_DATE >= ':FROM' and EVENT_NAME = 'dayFinished' and left(USER_ID,6) not in EXCLUDED
)
select left(USER_ID,6) id, max(c) country, max(v) ver, count(*) days, count_if(lag > 120) offline_days,
       round(max(lag)/60,1) longest_h, to_char(min(t),'MM-DD') first, to_char(max(t),'MM-DD') last
from e group by 1 having count_if(lag > 120) > 0 order by 5 desc;

-- [C6] Old versions still played, and when. A player on an old version, ONLINE, more than 36 hours after the newest
--      release went live should have met the update card (UpdateGate): list them, compare `last` with the release times.
with e as (
  select USER_ID, USER_COUNTRY c, CLIENT_VERSION v, EVENT_TIMESTAMP t,
         datediff('minute', EVENT_TIMESTAMP, try_to_timestamp(EVENT_JSON:collectInsertedTimestamp::string)) lag
  from EVENTS where EVENT_DATE >= ':FROM' and EVENT_NAME in ('gameStarted','dayStarted') and left(USER_ID,6) not in EXCLUDED
)
select v, count(distinct USER_ID) players, count(distinct iff(lag <= 120, USER_ID, null)) players_online,
       to_char(min(t),'MM-DD HH24:MI') first_utc, to_char(max(iff(lag <= 120, t, null)),'MM-DD HH24:MI') last_online_utc
from e group by 1 order by 1;

-- [C7] The funnel's own sanity: more days finished than started, or days without a start, means lost events.
select EVENT_DATE d, count_if(EVENT_NAME='newPlayer') new_players, count_if(EVENT_NAME='gameStarted') launches,
       count_if(EVENT_NAME='dayStarted') day_starts, count_if(EVENT_NAME='dayFinished') day_ends,
       count_if(EVENT_NAME='dayLeft') day_left, count(distinct USER_ID) players
from EVENTS where EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED group by 1 order by 1;

-- [C10] Players who close the app to get away from an ad: a launch (gameStarted) that comes within 10 seconds of the
--       player's last event before it.
--       27 November to 11 December 2026: 18 of 29 players on 2026.11.24, 5 of 30 on 2026.11.30, none of 16 on 2026.12.07
--       (the first day after opening the app has no ad since then). Any on a newer version = an ad comes too early again.
--       These ads count at Unity (the ad started) and have no adWatched (it never ended).
--       12 December 2026: counted by launches, no longer by sessionID. On the Unity 6 build (2026.12.09) the sessionID
--       changes a few seconds after the launch, and the old query read that as "closed and opened again" (4 false hits).
with e as (
  select USER_ID u, EVENT_NAME n, EVENT_TIMESTAMP t, CLIENT_VERSION v,
         lag(EVENT_TIMESTAMP) over (partition by USER_ID order by EVENT_TIMESTAMP, EVENT_JSON:eventID::int) pt
  from EVENTS where EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED
    and EVENT_NAME not in ('sdkStart','clientDevice','newPlayer'))
select v, count_if(n = 'gameStarted') launches,
       count_if(n = 'gameStarted' and pt is not null and datediff('second', pt, t) <= 10) closed_and_reopened,
       count(distinct iff(n = 'gameStarted' and pt is not null and datediff('second', pt, t) <= 10, u, null)) players_who_did,
       count(distinct u) players
from e group by 1 order by 1;
