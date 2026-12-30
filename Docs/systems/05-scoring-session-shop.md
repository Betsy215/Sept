# 05 Money, stars, the save and the shop

> **Since 2026.12.28:** chapters of 20 days (`systems/08`), `StarRule.DayMoney` holds 20 lines a
> chapter, `DayPlan` sets the chances of an order's size on days 13 to 20 and chapter 3's share of two-cookie orders, the save
> has `daysVersion` (2) and `starDayGifts`, and chapter 2 has two new coin cards (`Chapter2Shop.Defs`;
> prices in `Docs/shop-chapters-2026-12-21.md`). Every test round: `Docs/balance-20-days.md`.

Last verified against the code: 26 November 2026; money, save, stars and shop sections updated to branch
`worktree-recipe-flow` (the chapter 3 release) on 21 December 2026; chapter 3's money, stars and shop cards on 23 December 2026. Paths are under `Assets/Scripts`. Prices and sale values are on
the report's Mechanisms page; the cards' prices live in `Assets/Scenes/Shop.unity`.
(The October 2026 deep note is in `Docs/history/systems_2026-10/`; it describes stars from money thresholds, a
nine-card shop, a far smaller save and a Shop that led straight to the next day.)

## Money (`Scoring/ScoreManager.cs`, `Utils/Money.cs` class `Pay`)

**Since 20 December 2026 (branch `worktree-recipe-flow`): tips and a day's pay.** The owner's idea, ticked on the report
("Build it this way"), then: "we made a big change to the game economy and mechanism ... updating the prices on the
items and in the store shop description shop panel ... balance ... tutorial ... just change it". `Pay.TipsOnly` = true:

- Served food pays nothing. The points table on the `ScoreManager` still feeds the level score (`GetCurrentScore`), which
  nothing shows any more.
- A customer served whole leaves a tip (`Pay.Tip`) by the patience flowers left when the last item is served (a served
  item fills the bar to the next whole flower first, so the count is whole): all flowers $ 5, one $ 1, evenly between.
  Chapter 1 (three flowers): 5 / 3 / 1. Chapter 2 (four): 5 / 4 / 2 / 1. No customer
  multiplies it since 24 December 2026 (before: Grandma 2, Chef 2, Businessman 3). `OrderSystem.CompleteOrder` passes the
  order's `displayTime`. A customer who leaves pays nothing, also for what was served.
- The day's pay at the day's end: 100 / 150 / 200 for 1 / 2 / 3 stars (`Pay.DayPay`, through the old
  `LevelManager.StarBonus` and `SessionManager.RecordLevelStars`): a day pays up to its best, a better replay pays the
  gain. Tips are paid in full on a replay (`payFactor` is 1); `Chapter.PayFactor` is 1 for every chapter.
- The day-end card: first row "Day's pay" (what was paid now), second row "Tips"; no star line
  (`DayEndPreview.SaleWords`, `LevelManager.ShowLevelCompletePopup`). The receipt over a customer: one line, "Tip: $ 5".
  In every chapter it stays 0.35 s and flies to the hen, shrinking (0.45 s; `SimpleScorePopup.NextFlyToScreen`,
  `FlyAndDestroy`): chapter 3 since 23 December 2026 (`Chapter3Proto.ReceiptOver`), chapters 1 and 2 since that night
  (`OrderSystem.CompleteOrder`, `MoneyFlipClock.HenScreenPoint`); a `HoldNext` (the Day 0 tip note) is waited out first.
- Old saves (`SessionData.payVersion` 0): `MigrateToDayPay` counts every finished day as paid for its best stars; the
  coins stay. Analytics `dayEarnings` = tips + the day's pay paid now (it was the level score).
- Prices went to about a third (a day pays about 150 to 280): the scene's cards by `Docs/tools/shop_prices.py`
  (Candies 35, Yoga 110, Coffee plates 130, PotGreen 150, Grandma 200, Oven 200, Coffee machine 220, Chef 240,
  Ice cream 300, PotFlowers 300, Businessman 450), kitchen decorations 120 / 190 / 220 / 250, the coin-to-star card 700,
  Daily Treats 10 / 20 / 30 / 60. The coin ad stays 50. (Since 2026.12.28, the owner: the coin ad 20; Daily Treats 10 / 20 / 30 and on day 4 a star alone; the treat ad 10 to 30.) Menu stickers carry no price (`Docs/tools/sticker_noprice.py`).
  On 21 December 2026 the coin cards went up a fifth (`Docs/tools/shop_prices_12days.py`, kitchen decorations in
  `KitchenDecor.Defs` 140 / 230 / 260 / 300; Candies 35 and the coin star 700 unchanged): every card's price today is in
  `Docs/shop-chapters-2026-12-21.md`.
- Chapter 3 pays the same way (`Chapter3Proto.Serve`, `CleanTable`): a counter order tips $ 5 / 4 / 2 / 1 by speed
  (`Pay.Tip` against `TipSeconds` 45 s + `TipSecondsPerExtra` 25 s for a second cookie; no customer multiplier); the
  drink at a table pays nothing by itself; wiping the table after the customer has left pays the table's tip, $ 5;
  the day's pay by stars.
- `Pay.TipsOnly = false` brings the rules below back (prices would have to follow).

**Before (live versions up to 2026.12.17):**

- Sale price per item: the points table on the `ScoreManager` in GameSceneOne (an unlisted food pays 0). Ice cream
  pays per scoop (`AwardItemPointsValue(food, scoops)`).
- Tip, when an order is completed: `item points × seconds left × timeBonusMultiplier / 100 × customer tip
  multiplier`, rounded to the nearest whole dollar when earned (`Money.Whole`, a half goes up; it was cents until
  26 November 2026); `timeBonusMultiplier` is 5 in the scene (10 until 3 December 2026; the owner halved tips: "too much coin").
- The wallet (`SessionData.totalScore`) is paid per order, not per item: on completion `Whole(items × payFactor) +
  Whole(tip × payFactor)`, on expiry `Whole(items served × payFactor)`, through `SessionManager.AddScoreImmediately`.
  `payFactor` is 0.5 on a replayed day (`LevelManager.ReplayPayFactor`), so the sale and the tip are each rounded to
  a whole dollar by themselves (7.50 → 8). Example: a $45 order with an $18 tip pays 45 + 18 on a first play and
  23 + 9 on a replay.
- The same two numbers go to the receipt over the customer, to the wallet, and into `ScoreManager.PaidSaleToday` /
  `PaidTipsToday`; the day-end card's Order sale and Tips lines read those sums, so the card is the sum of the day's
  receipts. The level score (`GetCurrentScore`, analytics `dayEarnings`) keeps the full value on a replay.
- A star bonus of 10 / 30 / 60 for 1 / 2 / 3 stars (`LevelManager.StarBonus`, `ThreeStarBonus` = 60 since 26 November 2026), paid up to the
  day's best: a better replay pays the difference (`SessionManager.RecordLevelStars`, `starBonusPaidDays`).
- Restart restores the wallet to the snapshot taken at the day's start (`SnapshotScoreBeforeLevel`, memory only) and
  re-adds a three-star bonus already paid. The pause menu's Home (`GoToMap`) does not restore it.
- No cents at all (owner, 26 November 2026): every amount that reaches the wallet is whole dollars (item prices,
  rounded tips and replay pay, the 100 bonus, Daily Treats, the coin ad's 50, shop prices). A save from before can
  hold cents: `LoadSession` floors `totalScore` once. The wallet is still a float that goes through
  `SessionManager.RoundToCents`; compare with `CanAfford`.
- Every money text goes through `Money.Format` (`Utils/Money.cs`): "$ 1814" (dollar sign, space, no comma;
  a part of a dollar is cut off, which only the day-end count-up has). Used by the hen (`MoneyFlipClock`), the
  receipt (`SimpleScorePopup`), the day-end card (`LevelManager`), the shop's EARNED line, its "Not enough points"
  message and the CoinStar card (`ShopManager`), and the map pill (`MapScreen`). Prices typed in `Shop.unity`
  ("$ 300", "$ 1400") and the painted menu stickers are not formatted by code.
- The receipt's tip level (`Scoring/SimpleScorePopup.cs` `LevelFor`): Perfect at 70 % or more of the order's time
  left, Nice at 40 % or more, else OK.

## Stars (`Scoring/StarRule.cs`, `Scoring/StarProgressBar.cs`)

**Chapters 1 and 2, since 24 December 2026: stars by the day's tips** (owner: "since we don't really pay for the items
but only the tips, I think we can just use money amount to measure stars ... three stars should be almost perfect ...
I want three star to be achievable but challenging"; and "I want the case where player having no star and not able to
progress to happen, you know, occasionally"). `StarRule.ByMoney`; each day has a line (`StarRule.DayMoney[chapter][day]`,
`MoneyTarget`): three stars at the line, two at `MoneyTwoStarPercent` 70 %, one at `MoneyOneStarPercent` 55 %
(`MoneyLine`, `MoneyStars`), under that no star and the next day stays shut (`LevelManager.NoStar`). The bar
(`StarProgressBar.UpdateStars`) reads `ScoreManager.PaidTipsToday`, so the hen's stars fill as the tips come in. The
day-end card names the tips that open the next day, only when a day brought no star (`LevelManager.NoStarHint`; the line
"in tips for three stars" went on 26 December 2026). How the lines were set and tested:
`Docs/economy-2026-12-23.md`, section 10. `ByMoney = false` brings the rule below back.

**Before (live up to 2026.12.23):** stars come from customers, not money. A customer counts when the order closes:
served whole (`CustomersServed`) or lost (`CustomersLost`, including those served in part).

- `StarRule.Stars(served, lost)`: nobody lost = 3; served ≥ `Needed(customers, TwoStarPercent)` = 2, with
  `TwoStarPercent` 80 and `Needed = (customers × percent + 49) / 100` in whole numbers; served more than half = 1;
  else 0. Before any order closes the day stands at three stars.
- During the day the hen board shows the projected result (`StarsSoFar` with `StillToCome` from the pace so far).
  `StarProgressBar.CloseDay()` switches to the exact count; `LevelManager.OnLevelComplete` calls it before reading
  `GetEarnedStarsCount()`.
- `SessionData.levelStars[dayIndex]` keeps the best result per day.
- Stars are also a currency: `SessionManager.StarsAvailable` = sum of `levelStars` + `starsBought` (the 15 Stars
  purchase) + `starsGranted` (the day 9 gift, the test button) + `starsFromCoins` (the `CoinStar` card) − `starsSpent`.
  A new game keeps only `starsBought` (`StartNewSession`). Test builds add `TestStars` (100) on top; opening chapter 2
  or 3 on the game map spends 15 (`StarPrice`) and coins (`CoinPrice`, 500 and 1000; `systems/08`).
- A chapter 3 day counts its own stars (`Chapter3Proto.StarsNow`, `EndDay`) and puts them on the bar (`StarProgressBar.Live`
  while the day runs, `Force` at its end): since 23 December 2026 night by the day's money, `ScoreManager.PaidTipsToday`
  (counter tips and the $ 5 of each table cleaned; not the day's pay), against `DayMoney` ($ 50 to 80 by day since 24 December 2026,
  30 to 50 before): 3 = that many dollars, 2 = 70 %, 1 = 55 % (`StarRule.MoneyStars`, one rule for the whole game; it
  was 80 % and more than half). The tables count now, through their tip: a second
  table is worth about $ 10 a day in the model. Before that night: the customers served at the counter against
  `DayGuests`. Day table: `systems/08`.
- A day with no star is not saved as done (zero-star rule, `LevelManager.NoStar`; `systems/08`).

## The save (`Session/SessionManager.cs`)

One `SessionData` object, JSON in the PlayerPrefs key `FoodTruckSession`, written by `SaveSession()` after every
change. Fields, by group:

| Group | Fields |
| --- | --- |
| Progress | `totalScore`, `currentLevel` (running day index), `levelsCompleted` (unbroken run from day 1), `chapterDone` (days done per chapter), `levelStars`, `starBonusPaid`, `starBonusPaidDays`, `isActive`, `sessionStartTime` |
| Save versions | `flowVersion` (recipes by day, ten-day chapters), `daysVersion` (twelve-day chapters), `payVersion` (tips and a day's pay); each migration runs once in `LoadSession`, a new game starts at 1 |
| Owned | `purchasedFoodItems` (starts Bread, Coffee, Apple; recipes are added on their day by `GrantRecipe`), `recipeCardsSeen` (recipes whose card was shown), `purchasedCharacters` (starts Girl, Boy, Kid), `purchasedDecor`, `foodUpgradeKeys` + `foodUpgradeValues` (the upgrade dictionary: Coffee, CoffeeMachine, Oven, IceCream), `candies` |
| Menu and places | `enabledFoodItems`, `savedFoodPositions` (+ `otherTables`, `foodPlacesChapter`), `menuStickerPositions`, `kitchenPlaces` (+ `otherKitchens`, `kitchenChapter`), `kitchenLayout`, `handleTableY/KitchenY`, `handleTableSet/KitchenSet`, `kitchenAutoPlaced`, `kitchenDecor` + `kitchenDecorVersion` (the kitchen decorations shown and chapter 3's `C3Shop*` cards, looks only; a new game starts bare at version 1) |
| Stars as currency | `starItems`, `starsSpent`, `starsBought`, `starsGranted`, `starsFromCoins` |
| Seen flags | `tutorialSeen`, `tutorial2Seen`, `chapter2GiftSeen`, `arrangeTutorialSeen`, `menuTutorialSeen`, `candyGiftSeen`, `chapter2Claimed`, `chapter3Claimed` (opened on the game map), `day9StarGiven` (chapter 1's star day, now day 10), `chapter2StarGiven` (chapter 2's star day, now day 8), `chapter2MapSeen`, `bonusShown`, `lessonsSeen` (ids of the one-time day lessons, `DayLessons`) |
| NEW tags and journal | `newThings`, `newInBook`, `journal`, `journalNew`, `journalFilled`, `journalShown` |

- Old saves: `LoadSession` fills missing lists, switches every bought food on when `enabledFoodItems` is missing and
  adds Apple; `OvensOwned` derives a missing `Oven` level. Then `MigrateLiveToTwelveDays` (a store save, straight to
  twelve-day chapters), `MigrateToRecipeFlow` and `MigrateToTwelveDays` (saves of the 18-21 December test builds),
  `MigrateToDayPay` and `GrantPassedRecipes` (the recipes of days already done). New fields must tolerate being absent
  (null or 0).
- Progress helpers: `DaysDoneIn(chapter)`, `IsDayDone(dayIndex)`, `NextDayIn(chapter)`, `OnLevelCompleted`
  (a replay never moves progress back).
- Foods in play: `IsFoodItemActive` = owned and in season (`FoodChapter`: Bread, Apple and Coffee chapter 1,
  IceCream and Coconut chapter 2); `IsFoodItemEnabled` is always true (the menu book is look-only since 18 December
  2026). On a chapter 3 day only "Cookies" is active (`Chapter3Proto.DayOn`).
- Recipes by day (`RecipeDays`): chapter 1 day 2 Juice, day 5 Choux, day 8 Cake; chapter 2 day 1 IceCream, day 3
  Coconut, day 6 Cookies. `UpgradeDays`: chapter 2 day 8 the big ice cream station (`IceCreamUpgrade`, IceCream level
  2; `UpgradeComesToday` gives the four wells from that day's start). `RecipeCard.Prepare` grants them before the day is
  set up, `RecipeCard.Run` shows "NEW RECIPE!" with the day held.
- High score: `FoodTruckHighScore`, checked at a chapter's last day.

## The shop (`Shop/ShopManager.cs`)

- Opened by the day-end card's Next (chapter 3 days too); its Next (`LoadNextGameLevel`) opens the Map on the
  chapter's page (`MapScreen.EnterChapter`). The background is the chapter's (`Chapter.Art(.., "shop_bg")`).
- The look (`Shop/ShopCase.cs`, since 26 December 2026; the owner's pick "B2 with 2, paper label"): a white glass
  case. Cream posts, a mint top board and base board, a square pane of glass (the background blurred, a white veil,
  light streaks), three pill tabs in its top, three columns of cookies, a mint shelf under every row (empty shelves fill
  the rest), each price on a paper label with a dotted mint line (`case_label_N`, picked by the words' width). A price
  the wallet can pay is dark ink (`ShopItemController.PriceInk`), the others red. No arrow buttons: a finger drags the
  rows anywhere in the window (an unseen `Image` on the content), which fade at its top and bottom (`RectMask2D`
  softness). The journal book stands on the top board (`ShopCase.PlaceBook`, `ShopCookies.StandBookOn`). The case has
  its true shape: `ShopCase.Frame` sets the group's scale to 1 (the glass pane's group was 1 x 0.8, cookies a fifth
  too flat) and fits the case between the EARNED line and the buttons (as tall as the drawing on a phone, shorter on
  an iPad, where the EARNED line moves up for the book). Every size is the drawing's pixel times `ShopCase.U` (0.74).
  Pieces: `Resources/UI/case_*`, made by `Store/ui/shop_window_2026-12-26/round3/case_sprites.py`. Without the pieces
  the shop falls back to the glass pane of 19 November (`ShopGlass`), and without those to the flat panel.
- Cards are `ShopItemController`s (`itemName`, `price`, `itemType` Food / Character / Upgrade / Decor,
  `upgradeFoodType`). Scene cards are `ShopItemPrefab` instances; `ShopManager.Start` also builds runtime cards by
  cloning the Candies card: Remove Ads, 15 Stars, the star cards (yoga lady, Chef and Dining table locked, Kitchen
  upgrade) and the coin-to-star card (`CoinStar`, `CoinStarPrice` 700 since 20 December 2026; 2000 from 4 December,
  999 before), the kitchen decorations (`EnsureKitchenDecorCards`) and chapter 3's cards
  (`EnsureCookieShopCards`, `CookieShop`, only where `Chapter.Count` >= 3; below).
- The ice cream cup card (`EnsureIceCupCard`, `IceCupCardName` "IceCup", 27 December 2026; the owner: "let's start with
  3 cups then ... its one item and has different versions right? not sepreate items", "after purchase, the price
  changes", "when maxed out, not purchasable anymore"): an Upgrade card (`upgradeFoodType` = `IceCreamStation.CupUpgrade`)
  that sells one glass at a time. The save's level 1 to 4 is 3 to 6 glasses (`IceCreamStation.CupsOwned`;
  `MaxUpgradeLevel` 4); the station shows `Dishes` = the smaller of its places (`DishPlaces`, 4 or 6) and the glasses
  owned. The price is the next glass's (`IceCupPrices` 100 / 160 / 220, `SyncIceCupCard` after each buy and each
  refresh); the card is owned, and leaves for the book, only with the sixth glass (`IsOwned`, `CupStillSells`).
  `DayLockReason` locks it while the next glass has no place. Chapter 2 only (`UsableChapters`). An older save that has
  chapter 2 open keeps all six (`SessionManager.KeepIceCreamCups`, `cupsVersion`). The cookie is ChatGPT's
  (`Resources/Cookies/IceCup.png`, `Store/shop_cup_card_2026-12-27/single.py`). `ConfirmPurchase` logs the price paid,
  read before the buy.
- Recipe cards are gone from the shop (`RemovedCards`: Apple, Juice, Choux, Cake, Cookies, Coconut, IceCreamUpgrade; since
  24 December 2026 also Grandma and Businessman, who come with the days):
  they come with their day. Their cookies stay in the book once owned.
- Tabs (`TabOf`): `RemoveAds` and `DollarStars` → $; a card whose `itemName` or GameObject name starts with `Star` →
  Stars (paid with `BuyWithStars`); everything else → Coins. The $ tab shows only while the App Store offers a
  product (`DollarTabOffered`).
- Chapters (since 21 December 2026, branch `worktree-recipe-flow`): every card is listed in every chapter; a card whose
  item does nothing in `SessionManager.CurrentChapter` is locked with its chapters under the lock (`UsableChapters`,
  `ChapterLockReason`; table in `Docs/shop-chapters-2026-12-21.md`).
- `TryPurchaseItem` for coins: checks (owned, upgrade maxed, locked, affordable; candies have no cap since 26 November 2026), then pays first
  (`DeductScore`) and records (`PurchaseFoodItem`, `PurchaseCharacter`, `UpgradeFood`, `BuyCandies`,
  `BuyStarWithCoins`, `PurchaseDecor`); a failed record refunds. `ConfirmPurchase` logs `shopPurchase` on success.
- Owned things leave the shop for the book (`IsOwned`, `LeavesShop`, `ShopCookies`); candies, the star pack and the
  coin-star card stay, and the oven card stays until it has sold the second oven (`OvenStillSells`,
  `MaxUpgradeLevel` 2); the third oven is chapter 3's own card.
- **All coin prices went up about double on 30 December 2026** (the owner's word; in no build yet): list, model and reasons in `Docs/balance-20-days.md`, Round 6. A card's price stands in four places that must agree
  (price, tag, popup, buy button; the oven's tag is an object of its own in `Shop.unity`): check them with `Docs/tools/recipes/pricetags.cs` in the running shop.
- **Chapter 3's cards** (`CookieShop` in `Chapter3/Chapter3Proto.cs`, state of 23 December 2026). Coin cards, bought
  once, kept in `SessionData.kitchenDecor` (looks-only list, so no patience); usable in chapter 3 only, except the
  oven (`UsableChapters`). A card whose item the days have not brought yet is listed locked (`DayLockReason`).

  | Card (`itemName`) | Price | Effect | Locked until |
  | --- | --- | --- | --- |
  | Big decorating tray (`C3ShopBoard`) | $ 350 ($ 150 until 30 December 2026) | Two cookies on the board at once (`BoardSlots`) | from chapter 3's first day (`BoardOpen` true since 24 December 2026; "After day 2" before) |
  | Extra mug (`C3ShopMug`) | $ 300 ($ 100 until 30 December 2026) | A second red mug at the cocoa station. In 2026.12.24 and 2026.12.25 a guest who had a hot cocoa also left $ 6, not $ 5, when their table was wiped; out again since 26 December 2026 (owner: "Take the $ 1 out in the next release"), every guest leaves $ 5 (`CleanTable`) | "After day 4" (`CocoaShopOpen`) |
  | Third oven (`C3ShopOven`) | $ 600 ($ 240 until 30 December 2026) | The third oven, in every chapter's kitchen (sets the `Oven` level to 3). It was the Warm oven (ovens a third faster) until 23 December 2026; `OvenFactor` is 1 now | "After 2nd oven" (`OvensOwned` < 2) |
  | Big baking sheet (`C3ShopSheet`) | $ 400 ($ 150 until 30 December 2026) | 6 cookies a batch, not 4 (`Batch`) | |

  **Cabin decorations** (`Chapter3/CabinDecor.cs`, 24 December 2026): **two are in the game since 27 December 2026** (owner: "build shop item for these two
  and show me"; in no build yet): the Snow globe (`C3DecoGlobe`, $ 800; $ 160 until 30 December 2026) and the Winter dolls (`C3DecoDolls`, $ 650; $ 140 until 30 December 2026), redrawn in the kitchen's hand
  (`Store/cchapter_2026-12-27_shelf/game_art27.py` makes `Resources/Chapter3/deco/globe.png`, `dolls.png` and the two biscuit cards in `Resources/Cookies`).
  They stand on the cafe shelf: globe, hen, clock, dolls from the left, the four centred (`Chapter3Proto.ShelfX` 0.407, `ClockX` 0.575; the hen and the
  clock keep these places when nothing is bought). Their buy cards read like the kitchen's: "Decoration" and "For cabin" (`CabinDecor.ShopName`, `ShopWords`;
  the kitchen's: "Decoration", "For kitchen"; the owner, 27 December 2026: "for descriptoin use same line as the kitchen deo"). The other six are **NOT in the game** ("don't ship in game yet"): their art is out of
  `Assets/Resources`, and a card and a piece are made only where the art exists. Built and tested before that: eight coin cards, looks only, each with its
  own place in the cafe, usable in chapter 3 only: Orange wreath $ 120 (`C3DecoWreath`), Stockings $ 120 (`C3DecoStockings`), Winter dolls $ 140 (`C3DecoDolls`), Snow globe $ 160 (`C3DecoGlobe`), Snowy village $ 180 (`C3DecoVillage`), Sleepy cat $ 240 (`C3DecoCat`), Christmas tree $ 260 (`C3DecoTree`), Cabin stove $ 300 (`C3DecoStove`).
  Kept in `kitchenDecor` like the cards above; `ShopManager.EnsureCabinDecorCards` makes the cards, `CabinDecor.Build` draws
  the bought ones (the cat in a second call, before the tables' feet), `CabinDecorNight` dims them at night except the village
  and the stove, `CabinDecorNew` hangs a NEW label on them for the first 12 s of the day.

  No longer sold (`Sold()` false; kept in `Defs` so an old save's entry still resolves): Big cocoa jar (`C3ShopPot`),
  Second milk bottle (`C3ShopMilk`), Serving plate (`C3ShopPlate`). `Serves` and `MilkServes` are 4 for everyone; the
  holding plate is always on the table (`PlateOn`). Locked cards show the lock only, no words, and a tap on one says nothing (23 December 2026; the reasons in the table above are the rules, not shown text). Test builds give $ 1000 once per game (`SessionManager.TestMoney`, `testMoneyGiven`). Star shop: the Dining table (`StarTable`, 12 stars since 23 December 2026, about five days of chapter 3, locked "Opens
  with chapter 3" until chapter 3 is open) adds the cabin's second table (`Chapter3Proto.Tables`).
- Unity IAP starts here: `EnsureRemoveAdsCard` / `EnsureStarPackCard` call `RemoveAds.Init()` (`systems/09`).
- `Utils/RatingPrompt.cs` asks for Apple's rating popup once, when the Shop loads with three or more days in the
  unbroken run finished.
- `Shop/ShopFlourish.cs` keeps the NEW tags (PlayerPrefs `ftc_shop_seen_*`).

## Gotchas

- `PatienceMultiplier` counts every entry in `purchasedDecor`, so only the two flower pots may go through
  `PurchaseDecor`.
- The two coffee upgrade cards both have `itemName` `Upgrade` (they differ by `upgradeFoodType` and object name).
- Three `ShopManager` methods are called from Shop.unity: `LoadNextGameLevel`, `ConfirmPurchase`, `CancelPurchase`.
