-- The player record (Docs/analysis.md, "The player record"). Snowflake SQL for Unity's SQL Data Explorer, table EVENTS,
-- production environment. Build with: python3 build_checks.py players.sql <first day> > run_players.js
-- :FROM = first UTC day ('YYYY-MM-DD'). EXCLUDED = the owner's, the editor's and Apple's devices.
-- Scope: play on app versions 2026.12.23 and later (tips and a day's pay; live since 24 December 2026 14:45 UTC).
-- Save each result as it comes (tab separated, with its head line) in Desktop/Sept/Store/analysis/player_data_raw/
-- as X1_<first day>_<last day>.tsv and X2_<first day>_<last day>.tsv, then run players.py. The files hold whole
-- player ids: they never go into git.

-- [X1] Every player of the period, one row: who they are and what they did before these versions.
--      DEV is worked out here so that the device model never leaves Unity. BEFORE_* = play on older versions.
--      The model stands in the event `newPlayer`, not in `clientDevice` (until 28 December 2026 this query looked there and called every iPad an iPhone).
with s as (select distinct USER_ID u from EVENTS
           where EVENT_DATE >= ':FROM' and CLIENT_VERSION like '2026.%' and CLIENT_VERSION >= '2026.12.23' and left(USER_ID,6) not in EXCLUDED)
select e.USER_ID id, coalesce(max(e.USER_COUNTRY),'') c,
       coalesce(max(case when e.EVENT_JSON:deviceModel::string ilike 'iPad%' then 'iPad' when e.EVENT_JSON:deviceModel::string is not null then 'iPhone' end),'') dev,
       to_char(min(e.EVENT_TIMESTAMP),'YYYY-MM-DD HH24:MI:SS') first_ever,
       min_by(e.CLIENT_VERSION, e.EVENT_TIMESTAMP) first_version,
       count_if((e.CLIENT_VERSION < '2026.12.23' or e.CLIENT_VERSION like '26.%') and e.EVENT_NAME='dayFinished') before_days,
       coalesce(max(iff((e.CLIENT_VERSION < '2026.12.23' or e.CLIENT_VERSION like '26.%') and e.EVENT_NAME='dayFinished', e.EVENT_JSON:day::int, null))::string,'') before_furthest,
       count_if(e.EVENT_NAME='transaction') bought
from EVENTS e join s on s.u = e.USER_ID group by 1 order by 1;

-- [X2] Their events on these versions, one by one. A, B depend on the event:
--      dayStarted: day, foods on | dayFinished: day, stars, earnings | dayLeft: day, reason | shopPurchase: item, price
--      adWatched: kind (interstitial = between days, rewarded = coin video, dailyTreat), 1 = watched to the end
--      dayPurse (since 2026.12.28): day, coins and stars in hand as the day ends. `day` is the number that version sent: 12, 12 and 15 days
--      before 2026.12.28, 20 each since (players.py turns the old ones into the new ones).
--      adSlot (only those shown): day, kind, place | transaction: product | the others carry nothing.
select to_char(EVENT_TIMESTAMP,'YYYY-MM-DD HH24:MI:SS.FF3') t, left(USER_ID,8) id, CLIENT_VERSION v, EVENT_NAME n,
       coalesce(EVENT_JSON:day::string,'') day,
       coalesce(case EVENT_NAME when 'dayStarted' then EVENT_JSON:foodsOn::string when 'dayFinished' then EVENT_JSON:stars::string
                when 'dayLeft' then EVENT_JSON:reason::string when 'shopPurchase' then EVENT_JSON:itemName::string
                when 'adWatched' then EVENT_JSON:adType::string when 'adSlot' then EVENT_JSON:adType::string
                when 'transaction' then EVENT_JSON:productID::string when 'dayPurse' then EVENT_JSON:coins::string end,'') a,
       coalesce(case EVENT_NAME when 'dayFinished' then EVENT_JSON:dayEarnings::string when 'shopPurchase' then EVENT_JSON:price::string
                when 'adWatched' then EVENT_JSON:completed::string when 'adSlot' then EVENT_JSON:place::string when 'dayPurse' then EVENT_JSON:starsHeld::string end,'') b
from EVENTS
where EVENT_DATE >= ':FROM' and CLIENT_VERSION like '2026.%' and CLIENT_VERSION >= '2026.12.23' and left(USER_ID,6) not in EXCLUDED
  and (EVENT_NAME in ('gameStarted','newPlayer','tutorialFinished','dayStarted','dayFinished','dayPurse','dayLeft','shopPurchase','adWatched','transaction','gameEnded')
       or (EVENT_NAME = 'adSlot' and EVENT_JSON:result::string = 'shown'))
order by USER_ID, EVENT_TIMESTAMP, EVENT_JSON:eventID::int;

-- [X3] One row a player and UTC day, all versions, as one text with | between the fields: for "Player by player" on the day's card (dayplayers.py;
--      the owner, 31 December 2026). Save the lines as X3_<first day>_<last day>.txt in the same folder. Fields: day, id, country, device, version,
--      new (1), first day ever, launches, first and last event (UTC), minutes (gaps under three minutes), last tutorial line's number and words,
--      tutorial finished, days finished with their stars in the order played (the numbers that version sent).
with e as (select USER_ID u, EVENT_DATE d, EVENT_TIMESTAMP t, EVENT_NAME n, CLIENT_VERSION v, USER_COUNTRY c, EVENT_JSON j,
             lag(EVENT_TIMESTAMP) over (partition by USER_ID, EVENT_DATE order by EVENT_TIMESTAMP) p
           from EVENTS where EVENT_DATE >= ':FROM' and left(USER_ID,6) not in EXCLUDED),
f as (select USER_ID u, to_char(min(EVENT_TIMESTAMP),'YYYY-MM-DD') f0,
             max(case when EVENT_JSON:deviceModel::string ilike 'iPad%' then 'iPad' when EVENT_JSON:deviceModel::string is not null then 'iPhone' end) dev
      from EVENTS where USER_ID in (select u from e) group by 1)
select concat_ws('|', to_char(e.d,'YYYY-MM-DD'), left(e.u,8), coalesce(max(e.c),''), coalesce(max(f.dev),''), max(e.v), count_if(n='newPlayer'), max(f.f0), count_if(n='gameStarted'),
       to_char(min(t),'HH24:MI'), to_char(max(t),'HH24:MI'), round(sum(iff(datediff('second',p,t)<180, datediff('second',p,t),0))/60,1),
       coalesce(max(iff(n='tutorialStep', j:stepNumber::int, null)),0), coalesce(replace(max_by(iff(n='tutorialStep', j:stepText::string, null), iff(n='tutorialStep', t, null)), chr(10), ' '),''),
       count_if(n='tutorialFinished'), listagg(iff(n='dayFinished', j:day::string||':'||j:stars::string, null), ',') within group (order by t)) X
from e join f on f.u = e.u group by e.d, e.u order by 1;
