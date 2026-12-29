# MANUAL section 6 as it was until 28 December 2026

The game of November 2026 with later notes in between. History only; the game today: `Docs/MANUAL.md` section 6.

## 6. The game as it is now (24 November 2026)

**This section describes main (2026.12.17), which was the live game until 24 December 2026. It is NOT today's live
game.** The live game (2026.12.23, branch `worktree-recipe-flow`) differs in recipes, chapter lengths, the map, money,
the shop and chapter 3: read section 1's branch note, `Docs/architecture.md` and `Docs/systems/*.md` for it; what
is not named there (customers, patience, the table, the kitchen pieces, ads, purchases) still plays as written here.

Numbers players feel (sale prices, kitchen times, customers per day, day lengths, money) are on the report's
Mechanisms page, source `Docs/tools/report_page/mechanisms.html`; keep it current when they change.
How real players get through the days is on the report's Player data page (`players.html`, written by
`Docs/tools/analysis/players.py` from `Docs/player-data/players.json`; the owner gave this record to Claude to manage,
26 December 2026; `Docs/analysis.md`, "The player record"): players with five or more days in full, one line for the rest.

- **Flow:** MainMenu (scrolling iced-cookie background, `ScrollingBg`; cookie truck; Daily Treats) → Play/Continue →
  new game: the "Day 0" tutorial demo (`TutorialDirector.Run`; back since 29 November 2026 night, the soft opening
  inside day 1 is switched off, `TutorialDirector.SoftOpening`) → Map → day 1 → day-end → Shop → Map →
  tap a day → day card → Play → between-days interstitial (from day 2 on since 18 December 2026 (owner: "if no impact, let's add it back"), from day 4 since 7 December 2026, was day 6 from 29 November: owner, "i want to add between day ads starting day 4 instead of 6"; `MapScreen.FirstAdDay` = 3; off switch `InterstitialAdService.BetweenDayAdsOn`; Remove Ads, TestFlight
  and a 45 s spacing skip it) → GameSceneOne: arrangement (none on day 1, `GamePhaseManager.SkipsArrangement`; day 2
  teaches it on the real coffee machine and coffee bags, `ArrangeLesson`), Ready, the day → day-end journal page
  (stars, sale, tips; the Cookie sprinkles celebration, `StarCelebration`) → Next → Shop → Next → Map. Pause Home →
  Map. `UpdateGate` blocks an outdated copy with an UPDATE card once a store version is 36 h old (from 2026.11.23 on).
  `RatingPrompt` asks Apple's rating popup once, in the first shop after day 3.
- **Chapters:** `Chapter.DaysPerChapter = { 12, 16 }`, `Chapter.Count = 2`. Chapter 1 is the picnic field, chapter 2
  the beach (`Resources/Chapter2`: day and night backgrounds, cloth, palm, shop background; `Chapter.Art`). Day numbers
  restart per chapter for the player. **Chapter 2 opens after chapter 1 day 9** (`SessionManager.Chapter2OpensAfterDays`):
  day 9's star comes on a gift card when day 9 is reached, and when day 9 is finished the map opens chapter 2 by itself
  (`chapter2Claimed`, a chime, the truck drives to the arrow); days 10 to 12 stay playable. **Bonus days:** each
  chapter's last three days are hidden until the day before them is reached, then revealed once on the map
  (`MapScreen.BonusDays`, `SessionData.bonusShown`). The map truck is the truck cookie, stands at the next day and
  drives to a tapped day before its card opens. Chapter 2's first day: its own tutorial (waffle machine, blender,
  ice cream) and the gift of a fourth patience flower; every ice cream that day is a waffle bowl of one or two scoops.
- **Days:** a day lasts `dayDurationSeconds` (chapter 1: 48 s on days 1-2, 58 s from day 3; chapter 2: day 1 58 s with
  1-2 items per order and a customer every 6 s, days 2-16 75 s; was 95 s for all until 5 December 2026: owner "a same
  time for all of the days ... maybe shorter for first day", option A). A customer sets off every `timeBetweenOrders`
  (4 s chapter 1, 5 s chapter 2, 6 s on its first day), at most two waiting.
  The day ends when the clock is out and no customer is left (`LevelManager.TryEndDay`); `ordersPerLevel` no longer
  ends a day. No countdown; `DayNightTint` goes to dusk at 65 % and night at 85 % of the clock (fireflies and lit truck
  windows at night). The day's end, Restart, Home and the shop's Next stop the whole kitchen (`KitchenDay.End`).
- **Orders and patience:** `OrderSystem` keeps two slots (`ActiveOrder`; `TryServeItem` serves the oldest order needing
  the food). A customer thinks 2 s (three dots, `OrderSystem.ThinkSeconds`) before the order shows. Patience is three
  flowers in chapter 1, four hibiscus in chapter 2 (`PatienceMeter.BaseFlowers / Chapter2Flowers`), each as long;
  every served item fills the meter up to the next whole flower. The receipt rises where the bubble was with a tip
  level by flowers left: Perfect (green tag, the cha-ching), Nice (yellow), Just OK (grey) (`OrderSystem.ServedLevel`,
  sounds in `Resources/Audio/Orders`). Haptics on serve (`Haptics.cs`).
- **Money:** sale price per item (ScoreManager points table; Mechanisms has the list) plus a tip of price x seconds
  left x 5 % (was 10 % until 3 December 2026: "too much coin") x the customer's tip multiplier; a replayed day pays half (`LevelManager.ReplayPayFactor`); a star bonus
  of 10 / 30 / 60 for 1 / 2 / 3 stars, paid up to the day's best (a better replay pays the difference; `LevelManager.StarBonus`). `SessionManager` holds the wallet; the hen board (`MoneyFlipClock`) counts it.
- **Stars (since 2026.12.24):** chapters 1 and 2 by the day's tips against a line per
  day (`StarRule.DayMoney`; three stars at the line, two at 70 %, one at 55 %, in chapter 3 40 %, else none and the next day stays shut);
  no customer has a trait (no double tips, no hurry, no longer wait, no big order). Grandma and the Businessman are
  not sold any more: they come by day with a "NEW CUSTOMER!" card (chapter 1 days 4 and 7); the shop keeps the Yoga
  coach and the Chef. The tip receipt is a ticket (`Resources/UI/tip_ticket_0..2`). `Docs/economy-2026-12-23.md` section 10.
- **Stars, live:** from customers served whole, not money (`StarRule`, owner 14 November 2026): 3 = every customer, 2 = 80 %
  (`TwoStarPercent`, rounded to whole customers), 1 = more than half. The hen shows the projected end of the day.
  `LevelData.starThreshold1..3` are no longer read. Stars are also a currency: earned stars + bought (15 Stars, US$0.99)
  + granted (day 9) + bought with coins (1 star for 2000; was 999 until 4 December 2026) - spent (`SessionManager.StarsAvailable`).
- **Table:** cloth with a front drop into the bottom safe area (`TableLayer.UpdateClothFront`, `Resources/Table/cloth_front`,
  `Chapter2/cloth_front`; made by `Docs/tools/cloth_front.py`). The back band holds the fixed things aligned on one line
  (`TableBackRowAlign`): the pull handle to the kitchen (`PullHandle`, switch `KitchenButtonOverTable.Handle`; movable up
  and down while arranging), the hen, the flower pots (`DecorGate`, +15 % patience each) and the candy jar. Every food
  starts with its whole box inside the drag area. The coffee station row (machine, cups, tray; `FixedStation`) keeps
  its moved spot. A swipe right opens the kitchen, left closes it (`KitchenSwipe`).
- **Candy jar:** not on the table and not sold before day 3; when day 3's play begins the jar arrives on a gift card
  with two candies (`CandyGift`), then candies are a shop buy (three per buy). A tap gives one candy to the customer
  lowest on patience and fills their flowers to full (`CandyJar`, `SessionManager.Candies`).
- **Menu book:** `MenuBook` (button beside Ready during the arrangement): sticker carousel on the oven-note paper; a food
  plays when bought AND on (`SessionManager.IsFoodItemActive`, `SessionData.enabledFoodItems`, saved across days);
  no caps (`StationCap` 99), at least two on (`CanDisableFood`). Chapter-only foods (`SessionManager.FoodChapter`):
  Apple and Coffee chapter 1, IceCream and Coconut chapter 2; Cookies and Coconut stay locked in the shop until
  chapter 2 opens (`UnlockChapter`).
- **Kitchen** (`KitchenScene`, slides in over the table; its clock stops on pause, `KitchenClock`):
  ovens (one at the start, `OvenUpgrade` card 500 for the second and third, `SessionManager.OvensOwned`); a tap on an
  idle oven opens the recipe picker (`OvenPicker` in `OvenAssigner.cs`); bake times `OvenKitchenBase.BakeTimes`
  (Bread 5 s, Choux, Cake, Cookies 3 s). **Kitchen flow for choux and cake** (`KitchenFlow`): the bake lands on the
  baking tray or cake stand in the kitchen, the mixer runs, the fruit board cuts, the done picture sparkles
  (`DoneStyle 1`) and the table refills; it runs by itself (a tap starts the next step at once). Apples and coconuts
  grow back; the blender refills the ice cream wells (`KitchenBlender`). **Kitchen arrangement** (`KitchenArrange`):
  blender, board, whisk, basket, cake, coffee bags, baking tray, mixer and juice can be moved on the counter top
  (cabinet openings snap); a red piece keeps Ready off. Tap-me glows on usable things (`KitchenGlow`, `GlowFx`).
  The **Kitchen upgrade** (25 stars, `KitchenSpeed.Factor` 0.75) makes every kitchen wait a quarter shorter.
- **Chapter 2 foods:** **Ice cream** (`IceCreamStation` on the table, no purchase): wells of four scoops per flavour,
  two flavours until the "Two more flavours" card (900, `IceCreamUpgrade`); cones from a row of six refilled by the
  waffle machine behind the station (tap: a session bakes two); build a cone by tapping wells (up to three scoops), a
  tap on the cone serves the matching order (count and flavours, `OrderItemInstance.variant`). **Coconut** (700): picked
  from the palm in the chapter 2 kitchen, five on the tray.
- **Shop** (`ShopManager`, `ShopCookies`, `ShopCase`; since 26 December 2026, not released yet: a white glass case with mint shelves,
  paper price labels, no arrows, the book on top; `ShopGlass` is the pane before it and the fallback): three pill tabs, Stars | Coins | $
  (Coins first). Every card is an iced cookie; a bought cookie is eaten in bites with a crunch and the item leaves the
  shop for the book (`ShopManager.IsOwned`; candies, the star pack and the oven card until three ovens stay). NEW tags
  on unseen cards and tabs (`NewTag`); cards the player cannot afford show a red price and do not open. Locked cards
  show a padlock: Chef (20 stars) "Coming soon" and Dining table (20 stars, "Opens with chapter 3"). Coin prices on the branch (set by the balance of the 20-day chapters,
  `Docs/balance-20-days.md`): sold from chapter 1 on Yoga coach 130, Rug 140, Coffee plates 160, Green plant 180, Counter top
  230, Second oven 240, Third oven 240 (after the second), Coffee machine 260, Rail 260, Chef 290, Shelf 300, Flower pot 360
  (all as live); chapter 2 Ice cream cups 100 / 160 / 220 (one card, `ShopManager.IceCupPrices`), Faster waffles 240 and
  Bigger batch 280 (`Chapter2Shop`); chapter 3 Extra mug 100, Winter dolls 140, Big tray 150, Baking sheet 150, Snow globe 160; a star
  for 700 coins. Foods and the other customers come by day, not from the shop. Stars tab: the **yoga lady** (staff, 25 stars,
  `YogaHire`: poses in the background, each finished pose fills every waiting customer to full), Kitchen upgrade 25, Dining
  table 20, Night light 5 (live: 15, 15, 12, 3). $ tab: Remove Ads US$1.99
  (`RemoveAds`, stops the between-days ad only) and 15 Stars US$0.99 (`StarPack`, consumable), shown only while the
  App Store offers them; Restore purchases.
- **The book** (button above the shop's up arrow): a red book with three tabs: Journal (milestone pages, earned by
  `SessionManager.EarnJournal`: open, star3, icecream, cake, choux, machine, kitchen; `Resources/Journal`), Staff (once
  someone is hired), My cookies (owned things). A new page shows itself in the shop and flies into the book.
- **Customers:** Girl, Boy, Kid, Grandma, Businessman, Chef, Yoga (`Assets/Scripts/Customer`; next release: nobody has a trait, Grandma and the Businessman come by day, `Docs/systems/02`); the repainted set of
  13 November 2026 (faces kept). The Girl is forced only while a tutorial runs.
- **Daily Treats** (`DailyTreats.cs`, MainMenu): a four-day row on a mint card, 10, 20 and 30 coins, then a star alone on day 4 (from the release after 2026.12.25; live: 60 coins and the star),
  paid into the next Continue or new game (`ftc.daily.*` PlayerPrefs), waits until the first tutorial is done; "One more
  treat" rewarded ad after collecting (`DailyTreatsAd`).
- **UI look:** buttons are cookies that press down with a crunch (`CookiePress`), panels are paper (doily day card,
  journal page day end, receipt), hand-written font Delius in the shop popups and the book. 60 fps (`FrameRate`).
- **Ads, purchases, analytics:** Unity Ads (`AdsInitializer` retries a failed start: 5, 15, 30, 60 s then every 120 s;
  `InterstitialAdService`, `RewardedAdButton`); Unity IAP (`RemoveAds.cs`); Unity Analytics (`AnalyticsLog`: tutorial
  steps, day start/finish/left, purchases, ads; store builds to `production`, editor and TestFlight to `development`;
  a new event or parameter must be defined on the Unity dashboard first).
- **Test-only:** the "Chapter 2 test" main-menu button (editor and TestFlight only, `Chapter2TestButton`: everything
  bought, chapter 2's first day, 100 stars); a test-build count line on the day-end receipt.

