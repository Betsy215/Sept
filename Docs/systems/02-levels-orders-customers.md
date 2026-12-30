# 02 Days, orders and customers

Last verified against the code: 26 November 2026; day data, day end and money updated to branch
`worktree-recipe-flow` (the chapter 3 release) on 21 December 2026; the chapter 3 day on 23 December 2026. Paths are under `Assets/Scripts`. Per-day numbers (lengths,
beats, order sizes) are on the report's Mechanisms page, not here.
(The October 2026 deep note is in `Docs/history/systems_2026-10/`; it describes one customer at a time, days that
end on an order count and 14 level assets.)

## Day data

`LevelControl/LevelData.cs` (assets `Assets/Entity/Level<N>Data.asset`). `LevelManager.allLevels` in GameSceneOne holds
28 assets: Level1..12, then Level17..32. A day plays the asset at `Chapter.LevelSlotOf(dayIndex)`: chapter 1 (indexes
0-19) Level1..12, days 13 to 20 Level12 again; chapter 2 (20-39) Level17..32, days 17 to 20 Level32 again; Level13..16 are not played. `LastDayIndex` is
`Chapter.TotalDays - 1`. Chapter 3 (40-59) uses no LevelData: its day is `Chapter3Proto`'s (below).

| Field | Read by |
| --- | --- |
| `dayDurationSeconds` | `LevelManager` day clock |
| `timeBetweenOrders` | `CustomerManager.SpawnLoop` (seconds between arrivals) |
| `orderDisplayTime` | patience per order, before the multipliers below (chapter 2: 5.5 s since 30 December 2026, 5 s before) |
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

**A chapter 3 day** skips all of the above: `LevelManager.Start` → `Chapter3Start` (no table arrangement:
`GamePhaseManager.PlayWithoutTable`; `dayClockDisabled`), `Chapter3Proto` runs its own clock (`DaySeconds` 110 s since 2026.12.28; 150 s in the live game up to 2026.12.25), customers and
orders, then calls `LevelManager.Chapter3DayDone(stars)`, which saves the day like `OnLevelComplete` and shows the same
card. In short (numbers are statics at the top of `Chapter3/Chapter3Proto.cs`; the day table is in `systems/08`):

- **Start:** day 1 runs the tutorial the first time (`Chapter3Tutorial`, the clock held). From day 2 the day's cards
  come first, then the kitchen opens to arrange its two pieces, and Ready starts the day (`ArrangeFirst`,
  `systems/04`).
- **Counter:** one customer at a time, the next one `SpawnGap` 10 s after the last walked in, once the counter is
  free. The order is 1 cookie (60 %) or 2 different ones, drawn from the open designs (today's new ones
  `NewDesignShare` 40 % of the time). Four snowflakes over the order show the patience
  (`Chapter3Flakes.cs`, since 28 December 2026, after 2026.12.25; before that no waiting bar and nobody left): `WaitTime` 45 s, 25 s more for
  a second cookie, a quarter of it per flake; the first of two cookies served fills the melting flake; all four gone and the customer
  leaves unpaid. Held whole for the tutorial's guest; none for guests at the tables.
- **Cookies:** the kitchen's ovens bake a batch onto the trays (`OvenBatch`, `Deliver`); a tap on a tray puts a cookie
  on the decorating board (one place, two with the Big decorating tray); creams and the jar in any order, a wrong
  cookie goes in the trash can. A tap on a finished design sends it to the customer who ordered it; one nobody
  ordered waits on the holding plate (two places since 23 December 2026 night, `PlateSlot`; always on the table; "serving plate" before 23 December 2026).
  Since 23 December 2026 any cookie can rest there: a tap on a decorating-tray cookie with an empty hand, or a tap on
  the plate itself (`TapPlateSpot`), moves it over at any stage; a tap on a plate cookie serves it when finished and
  ordered, else brings it back to the decorating tray (`TapPlate`).
- **Tables:** a customer served at the counter sits down if a table is free and clean (`Tables`: one, two with the
  star shop's Dining table), asks for one drink `DrinkAfter` 2.5 s later, eats `EatSeconds` 10 s, and leaves
  `SeatStay` 3 s after both. The plate shows the ordered cookies themselves
  (`OnGuestPlate`, the order bubble's pictures turned and flattened on `table_plate_clean`; 26 December 2026, before that one fixed picture, `table_cookies`); a small candle
  (`table_candle`) stands at the front of each table. The table is then dirty (empty plate, crumbs, a cleaning sign): a tap wipes it in
  `CleanSeconds` 1.6 s and pays the table's tip. A seated customer has no patience either: left unserved, they keep
  the table for the rest of the day.
- **Drinks:** milk until day 3, milk or hot cocoa from `CocoaDay` 4. Milk: a tap on the carton or the bottle picks it
  up, a tap on the seat (customer, table or bubble: `TapSeat`) pours; `DrinkServes` 4, refilled by the kitchen's
  carton. Cocoa: the station on the serve table (`TapCocoa`): the powder bag and a red mug on one small tray, one
  object. A tap makes a cocoa in the empty mug: the bag pours (`CocoaPourSeconds` 1.1 s), the spoon stirs
  (`CocoaStirSeconds` 1.9 s), about 3 s like the coffee machine's cup; a tap on the full mug serves it and an empty
  mug stands there again. The bag holds 4 serves and is refilled by the kitchen's cocoa bag (`TapBig`). The shop's
  Extra mug adds a second mug (in 2026.12.24 and 2026.12.25 it also added $ 1 to the table tip of a guest who had a cocoa; the owner took
  that out again on 26 December 2026, for the release after 2026.12.25).
- **Stars and the end:** at `DaySeconds` (110 s; 150 s up to 2026.12.25) the day ends at once (`Update` → `EndDay`); stars by the day's money (the tips paid
  today: counter tips and the $ 5 of each table cleaned) against `DayMoney` (3 = that many dollars, 2 = 70 %,
  1 = 40 % since 28 December 2026, `StarRule.CabinOneStarPercent`, 55 % in chapters 1 and 2 and in 2026.12.25; `StarRule.MoneyStars`; since 23 December 2026 night, before that by the customers served at the counter
  against `DayGuests`). The star count follows the money during the day; the hen draws no stars, they show on the day end card (`StarProgressBar.Live`).
  Evening and night by `Chapter3Night` (65 % and 85 % of the day).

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
  - minimum items = the level's minimum, clamped to the level maximum;
  - time = `orderDisplayTime` × decor bonus (`SessionManager.PatienceMultiplier`: +15 % per
    entry in `purchasedDecor`) × chapter bonus (4/3 in chapter 2, with the fourth flower).

**No customer has a trait since 24 December 2026** (owner: "chef has nothing special, no one has anything special,
remove all the sepcial features off all customers"). `GirlCustomer`, `BoyCustomer`, `KidCustomer`, `GrandmaCustomer`,
`BusinessmanCustomer`, `YogaCustomer` and `ChefCustomer` differ only in their pictures; `CustomerController` has no
`TipMultiplier`, `MinOrderItems`, `ExtraOrderItems` or `OrderTimeMultiplier` any more, and `Customer/CustomerPerks.cs`
(the same day's short-lived candy / tray / one-item perks) is deleted. Until then: Grandma tipped double, the
Businessman triple and hurried (0.75), the Yoga customer waited 1.5 times as long, the Chef ordered the level's biggest
order and tipped double.

**Who has which customer** (owner, 24 December 2026: "let's only keep yoga lady and chef as new customer in shop ...
for all customers, unlock them along the way, use a new customer cards, just like new recipe ... spread them out in
chapter 1, espiecally the days we don;'t have new recipe shown"):

| Customer | How the player gets them |
| --- | --- |
| Girl, Boy, Kid | owned from the start (`SessionData` constructor); they are also the owner's day 1 line (`CustomerManager.Day1Line`) |
| Grandma, Businessman | **by day**, free, with a "NEW CUSTOMER!" card: `SessionManager.CustomersByDay` in that order at `SessionManager.CustomerDays` = chapter 1 day 4 and day 7 (the recipes come on days 2, 5 and 8); a player who is at the beach before those days gets them on chapter 2's days 2 and 4. Their shop cards are in `ShopManager.RemovedCards`; whoever bought them keeps them |
| Yoga coach, Chef | shop cards ($ 280, $ 600; $ 130, $ 290 until 30 December 2026): the card shows the price and the green "Hire her / him later with stars" note, nothing else (the four `popupInfoText` values in `Shop.unity` are the price only) |

`SessionManager.CustomersDueAt(dayIndex)`: none in chapter 3 (everybody is seated there anyway); a slot counts as
reached when it is in the day's chapter at or before the day, or its day is finished (`DaysDoneIn`); the next missing
customers of `CustomersByDay` are given until the player holds as many as slots are reached, so a save that is past
both days gets both cards at its next day. `RecipeCard.Prepare` gives them (`PurchaseCharacter`, no charge) and queues
a card with the key `RecipeCard.Customer + name` ("Who:Grandma"); the card's title is "NEW CUSTOMER!", its picture
the shop's iced cookie of the customer (`Resources/Cookies/<name>`).

The hired yoga lady in the background (`Customer/YogaHire.cs`, a star-shop item) is a different thing from the Yoga
customer.

## Gotchas

- `GamePhaseManager` toggles `OrderSystem.enabled`; its `OnEnable` rebuilds the food list, so the list reflects the
  table when play starts.
- A customer who leaves with part of the order served counts as lost for the stars; that part is paid only under the
  old money rule (`Pay.TipsOnly` false).
- `OrderSystem.perfectTimeFraction` and `LevelData.ordersPerLevel` are still serialized; neither drives play.
