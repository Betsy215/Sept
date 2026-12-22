# 02 Days, orders and customers

Last verified against the code: 26 November 2026; day data, day end and money updated to branch
`worktree-recipe-flow` (the chapter 3 release) on 21 December 2026. Paths are under `Assets/Scripts`. Per-day numbers (lengths,
beats, order sizes) are on the report's Mechanisms page, not here.
(The October 2026 deep note is in `Docs/history/systems_2026-10/`; it describes one customer at a time, days that
end on an order count and 14 level assets.)

## Day data

`LevelControl/LevelData.cs` (assets `Assets/Entity/Level<N>Data.asset`). `LevelManager.allLevels` in GameSceneOne holds
28 assets: Level1..12, then Level17..32. A day plays the asset at `Chapter.LevelSlotOf(dayIndex)`: chapter 1 (indexes
0-11) Level1..12, chapter 2 (12-23) Level17..28; Level29..32 and Level13..16 are not played. `LastDayIndex` is
`Chapter.TotalDays - 1`. Chapter 3 (24-35) uses no LevelData: its day is `Chapter3Proto`'s (below).

| Field | Read by |
| --- | --- |
| `dayDurationSeconds` | `LevelManager` day clock |
| `timeBetweenOrders` | `CustomerManager.SpawnLoop` (seconds between arrivals) |
| `orderDisplayTime` | patience per order, before the multipliers below |
| `minOrderItems`, `maxOrderItems` | order size |
| `ordersPerLevel` | only the no-customer fallback flow and `DayNightTint`'s fallback; it does not end a day |
| `starThreshold1..3` | nothing that decides stars (`StarRule` does) |

## The day (`LevelControl/LevelManager.cs`)

1. `LoadLevel` → `ApplyLevelSettings` → `StartLevel`: arrangement phase.
2. `Utils/GamePhaseManager.cs`: `StartArrangementPhase` enables dragging and disables `OrderSystem` and
   `CustomerManager`. Day index 0 skips it (`SkipsArrangement`). Otherwise `OnDoneButtonClicked` needs both places
   ready: Ready on the table (no overlapping items) opens the kitchen, Ready in the kitchen (no red piece,
   `KitchenArrange.AnyRed`) closes it; then food positions are saved, `KitchenArrange.Commit()`, `StartPlayPhase`.
3. `StartPlayPhase` logs `dayStarted`, enables the two systems and calls `LevelManager.StartGamePlay`: the clock
   starts at `dayDurationSeconds`, `YogaHire.StartDay`, the first customer is spawned.
4. `LevelManager.Update` counts the clock down (not while `OrderSystem.freezeTimer`). `TryEndDay` ends the day when
   the clock is at 0 and there is no open order and no customer on screen; it is called from the clock, from
   `OnOrderClosed` and from `OnCustomerLeft`.
5. `OnLevelComplete`: `StarProgressBar.CloseDay()`, `SessionManager.OnLevelCompleted` (skipped for a day with no star
   that was not done before: the zero-star rule, `NoStar`), `RecordLevelStars` (the day's pay 100 / 150 / 200 since
   20 December 2026, `Pay.DayPay` through `StarBonus`; paid up to the day's best), `AnalyticsLog.DayFinished`,
   `KitchenDay.End()`, both systems disabled; 3 s later `ShowLevelCompletePopup` shows the day-end card ("Day's pay"
   and "Tips"; "NO STAR YET" with "Earn a star to open the next day" on a zero-star day).

`DayNightTint` reads the clock: dusk at 65 % of the day, night at 85 %.
`ScoreManager.payFactor` is 1 while `Pay.TipsOnly` (tips are paid in full on a replay); with the old money rule a day
already finished paid `ReplayPayFactor` 0.5 of its order money.

**A chapter 3 day** skips all of the above: `LevelManager.Start` → `Chapter3Start` (no arrangement:
`GamePhaseManager.PlayWithoutTable`; `dayClockDisabled`), `Chapter3Proto` runs its own 150 s clock, customers and
orders, then calls `LevelManager.Chapter3DayDone(stars)`, which saves the day like `OnLevelComplete` and shows the same
card. `Docs/chapter3-prototype.md`.

## Orders (`ItemsAndOrders/OrderSystem.cs`)

- `maxConcurrentOrders` is 2 in the scene: two slots, each with its own bubble set and `ActiveOrder` (items, timer,
  `displayTime`, `tipMultiplier`, `startedAt`).
- `StartOrderForCustomer`: the size is random between the customer's minimum (clamped) and `maxOrderItems`; each item
  is drawn from `activeFoodTypes` with repeats allowed. `forcedNextOrder` (tutorials) replaces the draw once.
  `activeFoodTypes` = the active table items that have an entry in `availableFoods` (rebuilt in `OnEnable`).
- The customer thinks first (`ThinkSeconds` 2 s, three dots): patience does not run and nothing can be served to
  that order. Not for forced orders.
- `TryServeItem(food, variant)`: goes to the oldest open order (by `startedAt`) that still needs the food; variant is
  only used by ice cream. A serve adds the item's points to the order, refills patience up to the next whole flower
  (`RefillPatience`, `PatienceMeter.OnItemServed`) and completes the order when everything is served.
- `CompleteOrder`: tip level from the time left (`SimpleScorePopup.LevelFor`), `ScoreManager.AwardOrderCompletionBonus`
  (with the order's `displayTime`, for `Pay.Tip`), `customersServed++`. `ExpireOrder` (timer at 0): nothing is paid
  while `Pay.TipsOnly` (before: the points of what was served), no tip,
  `customersLost++` (and `customersLostPartly` when something was served).
- Patience flowers: `Customer/PatienceMeter.cs`, `BaseFlowers` 3, `Chapter2Flowers` 4.
- Candy (`Utils/CandyJar.cs`, a tap on the jar): the open order lowest on patience gets its full time back, in the
  tap's own frame (`OrderSystem.LowestForCandy`, `GiveCandyTime`). What shows is `Utils/CandyEffect.cs`, parts added up
  in `CandyJar.Effect`; since 11 December 2026 the owner's pick 1 + 2 + 4: a candy flies to the customer (0.35 s),
  the flowers that were held (`PatienceMeter.HoldFlowers`) bloom one by one with a climbing pop (`BloomOneByOne`),
  the customer wears the happy face and hops with three hearts (`CandyHop`, in LateUpdate because the Animator writes
  the customer's position every frame). About a second, nothing waits for it. 0 = the old look (one flower bounces).

## Customers (`Customer/CustomerManager.cs`)

- `SpawnLoop`: waits for a free slot (two at most) with nobody still walking in, spawns one, waits
  `timeBetweenOrders`; stops when `LevelManager.DayOver`.
- `SelectCustomerForLevel`: random among the prefabs whose name (minus "Customer"/"Prefab") is in
  `purchasedCharacters`, never the one already standing in the other slot; the Girl while a tutorial runs.
- `OnCustomerReachedService` works out the order's values, then `HandleCustomerOrderDelay` waits the customer's
  `OrderDelay` and calls `StartOrderForCustomer`:
  - minimum items = `max(level minimum + ExtraOrderItems, MinOrderItems)`, clamped to the level maximum;
  - time = `orderDisplayTime` × `OrderTimeMultiplier` × decor bonus (`SessionManager.PatienceMultiplier`: +15 % per
    entry in `purchasedDecor`) × chapter bonus (4/3 in chapter 2, with the fourth flower).

| Customer | Class | Differs from the base |
| --- | --- | --- |
| Girl, Boy, Kid | `GirlCustomer`, `BoyCustomer`, `KidCustomer` | nothing (the Kid's minimum of 4 was removed on 25 November 2026) |
| Grandma | `GrandmaCustomer` | `TipMultiplier` 2 |
| Businessman | `BusinessmanCustomer` | `TipMultiplier` 3, `OrderTimeMultiplier` 0.75 |
| Yoga | `YogaCustomer` | `OrderTimeMultiplier` 1.5 |
| Chef | `ChefCustomer` | `MinOrderItems` 99, so always the day's maximum; `TipMultiplier` 2 since 20 December 2026 |

Girl, Boy and Kid are owned from the start (`SessionData` constructor); the others are shop cards.
The hired yoga lady in the background (`Customer/YogaHire.cs`, a star-shop item) is a different thing from the Yoga
customer.

## Gotchas

- `GamePhaseManager` toggles `OrderSystem.enabled`; its `OnEnable` rebuilds the food list, so the list reflects the
  table when play starts.
- A customer who leaves with part of the order served counts as lost for the stars; that part is paid only under the
  old money rule (`Pay.TipsOnly` false).
- `OrderSystem.perfectTimeFraction` and `LevelData.ordersPerLevel` are still serialized; neither drives play.
