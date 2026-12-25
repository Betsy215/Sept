**Owner, 3 Dec 2026:** reviewed: "all those are fine"; nothing here is to be fixed unless the owner asks again.

# Code review, 2 December 2026

A read-only review of `main` at `96993e4a`, the day 2026.11.30 (build 4) went live. It covers the ~250 commits since
the review of 25 November (`06bccc1f`, `Docs/history/review-2026-11-25.md`). Nothing in the code was changed by this review.
The things the 25 November review listed as "Checked and clean" were not checked again.
Compile check (the csc command in `CLAUDE.md`, `900b0aEDbg.dag`): **0 errors**.

Severity: high = progress, money or stars lost, a soft-lock, or every player sees it; medium = players notice; low = an edge case or data only.
"Confirmed" = the code path was followed to the end. "Likely" = read in the code but not reproduced, with the reason given.

## New findings (changes since 25 November)

| id | sev | what | where | status |
| --- | --- | --- | --- | --- |
| C1 | medium | **The kitchen's last reset can leave the choux tray and the mixer red, so Ready stays grey.** `FirstCheck` writes a seat on the counter into `def.foot`, but that seat only lasts for the current app run. After a restart, `def.foot` is the place under the counter again: tray (0.2861, 0.2906), mixer (0.40, 0.2906). These are side by side in the same opening and their boxes overlap (phone: tray x 182-379, mixer x 319-463; iPad: 259-456 and 427-571). The final `if (AnyRed && fresh)` block sends every piece to `def.foot`, so both land there and both turn red. Steps: Choux on the menu, tray and mixer seated on the counter in an earlier session; the player had moved the basket or the board onto the cake's spot; buy Cake; restart the app; next morning the cake is red, the 30 Nov loop skips the tray and mixer (they are not red yet), and the final reset makes them red. The 30 Nov `Home[n]` fallback can do the same when both go under the counter. The player gets out by dragging one piece. The final-reset part is older than 25 Nov, so it is also in the live version. | `Kitchen/KitchenArrange.cs:446-457` (Defs at `:55`, `:58`) | likely: path followed, overlap worked out from the Defs, not reproduced in the editor |
| C2 | low-medium | **iPad (4:3): the mixer fits in no kitchen cabinet.** Its visible height is 0.97 x 211 = 205 units. Cabinet heights on an iPad are 176 (shelf), 187 (big opening) and 198 (small openings), so `TooBig` marks it red in every cabinet. On a phone they are 224-253, so it fits there. Every fallback that puts the mixer under the counter on an iPad makes it red (C1, `Home[n]`, a full counter in `FirstCheck`). The player can only keep it on the counter. | `Kitchen/KitchenArrange.cs:58, 346, 361` | confirmed by the numbers (the iPad area 1247 x 1663 is from the code's own comment) |
| C3 | low | **A food switched on in the menu book while arranging is not pushed off the station.** `ReapplyServeableItems` only turns the food on again. `PushOthersOff` and `ApplyDefaultPlaces` run only when the arrangement phase starts. Chapter 2 steps: switch the Coconut off for a day (`UpdateFoodPositions` keeps only that day's foods, so its place is dropped); the next morning switch it on in the book; it appears at its scene place under the ice cream station and Ready is grey. This is the 30 Nov finding again by another route; the 1 Dec fix `0c6ddeae` covers only the morning load. The player can drag the station away. | `LevelControl/LevelManager.cs:512`, `Utils/MenuBook.cs:279`, `Utils/GamePhaseManager.cs:138-140` | likely: whether the station blocks the tap under it was not followed |
| C4 | low | **The new drag-rule fallback in `PushOthersOff` does not see the coffee machine or its tray.** `DraggableFood.HasOverlap` tests only the foods in `allFoodItems` and the pull handle. On a full chapter 1 table, the fallback can place a food on the machine; the machine's own overlap test then greys Ready until the player drags the food off. The fallback also needs dragging to be set up first; it is, by the second `StartArrangementPhase` call on every day except day 1. | `Utils/FixedStation.cs:194-205`, `ItemsAndOrders/DraggableFood.cs:371` | confirmed, rare |
| C5 | low | **The Day 0 demo can skip its flowers lesson.** The demo lets one more customer in and waits at most 12 s for her order. If she is late (a slow device), the step is skipped: `HoldArrivals` stays false, `customerManager.enabled = false`, and the end card opens while she walks in behind it. No lock, and the coins are restored; that player just never sees the flowers note. | `Tutorial/TutorialDirector.cs:425-466` | likely (timing) |
| C6 | low | **Tutorial analytics.** (a) Chapter 2's demo logs `tutorialStep` events through the same `Say()`, numbered from 1 again, but never logs `tutorialFinished`: its Let's go returns before line 1029. In the data that looks like players leaving the tutorial (this was already so before 25 Nov). (b) The Day 0 rework changed the steps (Welcome board, tip and flowers notes, one apple), so step N on 2026.11.30 is not step N on 2026.11.24: split any funnel by app version. | `Tutorial/TutorialDirector.cs:1017-1029, 1137` | confirmed |
| C7 | low | **Analytics: `shopPurchase.price` now also carries star prices.** The Night Light (`StarLight`, 3 stars) and the other star items are logged through `ConfirmPurchase` with their star price, in the same field as coin prices (this widens R14). Kitchen decorations are logged correctly, at their coin price. | `Shop/ShopManager.cs:1091` | confirmed |
| C8 | low | **The coffee animator's speed is never set back.** Each brew sets `animator.speed` to 5/4 (one cup) or 6.92/5.92 (two cups) and nothing resets it to 1, so every other state of the machine's animator runs that much faster. Harmless if the idle state does not move; worth one look in the editor. | `Food/Coffee/CoffeeMachine.cs:131` (since `9c12e4c6`) | confirmed, effect not seen |
| C9 | low | **Day 1 always shows the "Soft opening" board, every replay of day 1 included.** This matches the wording of 29 Nov (`DayBoard`: day 1 "Soft opening", other days "We're open!"), but the soft-opening lesson the words referred to is switched off. Owner's call. | `LevelControl/LevelManager.cs:633` | confirmed |

Not a bug, but easy to miss: day 1 is still easier than the level data says, also with the soft opening switched off. `CustomerManager.SoftOpening` checks only "level index 0 and no demo running", not `TutorialDirector.SoftOpening`, so on every day 1 play (replays too):
- customers wait 11 s;
- the first three order one item and wait 14 s.

This is the owner's ideas 1 and 4 of 28 Nov (`a6452ba0`) and is described in `systems/01`. See `Customer/CustomerManager.cs:56-57, 300-306`.

## Items still open from 25 November

| id | status on 2 Dec | where |
| --- | --- | --- |
| R4 map soft-lock (chapter 2 page, `chapter2Claimed` false) | **Fixed** 30 Nov: `ShowPage` now starts `Day9Moments` when `Build` sets a pending flag. This also covers the new chapter 2 star day (`pendingStar2`). | `Map/MapScreen.cs:228-236` |
| R5 part candy refill charged in full | **Gone**: candies have no cap since 26 Nov (`4a538703`); every buy adds three and the shop never refuses. | `Session/SessionManager.cs:1093-1097` |
| R6 an ad that never calls back | **Still present, unchanged.** The interstitial watchdog stops at ShowStart and the map's `leaving` stays true. The Daily Treats extra ad has no load or show timeout (`loading` / `showing` can stick). The shop coin ad is unchanged. Fewer players reach it now that between-day ads start at day 6. | `Ads/InterstitialAdService.cs:186-201`, `DailyTreats/DailyTreatsAd.cs:66, 76-82, 93-103` |
| R9 money shown three ways | **Mostly fixed.** One format, `Money.Format`. Day-end look E keeps the day's amounts written and adds "Today $ n", so the "$ 0 at the end" problem is gone. Left over: the "Earned" line is still the wallet total. | `Utils/Money.cs`, `LevelControl/DayEndPreview.cs` |
| R13 candy spent for nothing | **Still present.** `GiveFlowerToLowest` returns true even when the lowest customer is already full. | `ItemsAndOrders/OrderSystem.cs:702-712` |
| R14 analytics gaps | **Still present:** `dayEarnings` is the full-rate score; star buys are logged at star prices (C7); Remove Ads and 15 Stars are not logged; there is no served/lost count; Pause > Home (`GoToMap`) logs no `dayLeft`. | `LevelManager.cs:675, 942`, `ShopManager.cs:1091`, `Purchases/RemoveAds.cs` |
| R15 15 Stars could be credited twice | **Still present.** The stars are saved before the transaction id. | `Purchases/RemoveAds.cs:185-191` |
| R16 two cards named `Upgrade` | **Still present** in `Shop.unity` (2 x `itemName: Upgrade`). The NEW-tag seen key (`ftc_shop_seen_<itemName>`) and the analytics name are still shared. The book and arrange key (`KeyOf`) use `upgradeFoodType` and are fine. | `Assets/Scenes/Shop.unity`, `Shop/ShopFlourish.cs:13` |
| R17 tutorial caption 1000 wide | **Fixed**: the notes are 940 wide (`NoteWidth`). One leftover `1000f` at `TutorialDirector.cs:1330` is not a shown note. | `Tutorial/TutorialDirector.cs:1155` |
| R18 small visuals | Ready no longer covers the jar (fixed 26 Nov). The rest was not rechecked. | |
| R19 `accelerometerFrequency: 60` | **Still present.** | `ProjectSettings/ProjectSettings.asset:14` |

From the TODO list the 25 Nov review quoted:
- **CoffeeMachine still missing from `FoodChapter`** (confirmed, `SessionManager.cs:266-269`).
- **Missing script on the MainMenu Canvas** is still there (GUID `51c1a61e…` found once).
- **Pause > Home keeps mid-day coins:** still so; `GoToMap` restores nothing.
- **Served sound twice:** both callers still exist (`ServeableItem.cs:218`, `OrderSystem.cs:912`); not traced further.
- **Rewarded-ad labels:** not rechecked.

## Edge cases checked

- **First launch / new game:**
  - `StartNewSession` sets `kitchenDecorVersion = 1`, so the kitchen starts bare.
  - The coffee station and baskets start at the new middle places only while the save has no places at all.
  - Daily Treats coins collected before the game are paid in.
  - Continue stays grey until the tutorial is seen.
- **App killed mid Day 0:** the demo's coins stay in the saved wallet, but Continue is grey, so the player must press Play, which starts a fresh save. No coin farm and nothing lost.
- **App killed mid-day:** unchanged since 25 Nov; coins earned before the kill are kept, and the day replays.
- **Statics set by the tutorials** (`HoldArrivals`, `HoldFourth`, `SimpleScorePopup.HoldNext`, `DayBoard.Showing`, `ArrangeLesson`): all cleared on every exit path (`TutorialDirector.OnDestroy`, used-once fields, `OnDestroy` hooks). Pause, Home and Restart cannot be reached during a demo: the blocker canvas sits over the pause button.
- **Reinstall:** Remove Ads is rebuilt from the receipt when the first shop opens (Unity IAP starts there). Between-day ads now start at day 6, so a reinstalled buyer meets the shop long before any ad. Restore is still on the card.
- **Remove Ads bought:**
  - It is checked before every between-days ad.
  - The card stays for an owner even when the store does not answer (`Owned ||`).
  - The new `BetweenDayAdsOn` switch is true.
- **iPad (4:3):**
  - Tutorial notes (940) and the menu lesson banner fit.
  - The day board is sized by height.
  - The one-customer bubble shrink respects the safe area.
  - The mixer does not fit in a cabinet (C2).
- **An old save already in chapter 2:**
  - Beach outfits load for every customer class (all seven pairs exist in `Resources/Customers/Beach`; no animation clip keys the sprite).
  - The chapter 2 star day gives its one star the next time the chapter 2 page is shown (also via the arrow, thanks to the R4 fix).
  - Bonus days already past day 6 are marked shown with no animation.
  - The kitchen keeps its four decorations once (`levelsCompleted >= 1 || tutorialSeen`).
  - Days that had 1 or 2 stars now pay 10/30 when replayed; days that had the old 100 bonus count as fully paid.
  - Old cents are floored once on load.
  - `menuTutorialDue` is false (more than one day done).
- **Day 0 and chapter 2 demo replays:** `ReplayRequested` / `ReplayRequested2` are cleared in `Begin`, and `IsDue` stays true until Let's go, so the clock stays off.

Also checked and clean:
- `Money.Whole` on tips and replay pay; the day-end lines are the sum of the receipts.
- The `RecordLevelStars` bonus difference rule and the first-fill journal fix.
- `StarGiftCard(chapter2)` gives the star once (`chapter2StarGiven`).
- `MapScreen.IsBonusDay` and the chapter 2 bonus reveal at day 6.
- `FirstAdDay = 5` (absolute index, so every chapter 2 day may show an ad).
- Shop store prices refreshed when the store answers; `Drawable` currency codes.
- Kitchen decorations: bought into `kitchenDecor`, not `purchasedDecor` (no patience bonus); shown only when owned; owned state on the cards.
- The MenuBook lesson stops cleanly on Done or Ready.
- The day-2 handle lesson clean-up.
- `ClickPlay` / `ClickContinue` shared guard (R3).

## Docs that are now wrong

- **`CLAUDE.md:14`**: "Money is a float kept at whole cents". It has been whole dollars since 26 Nov; new amounts go through `Money.Whole`, and every display through `Money.Format`.
- **`Docs/MANUAL.md:119`, `Docs/systems/05-scoring-session-shop.md:31`**: `Money.Format` gives "$ 1814" with no comma (`57d33d4b`), not "$ 1,814".
- **`MANUAL.md:167`, `systems/05:23, 28`, `systems/02:36`**: star bonus "100 once per day". It is now 10/30/60 by stars, and a day pays up to its best (`LevelManager.StarBonus`, `starBonusPaid`). `systems/01:19` says "the three-star bonus kept".
- **`MANUAL.md:217`**: Daily Treats "50 coins a day". It is 30, 50, 70, then the gift 150 (`DailyTreats.DayCoins`).
- **`systems/05:88`**: "candy jar full" check in `TryPurchaseItem`. It was removed (no cap).
- **`systems/01:16`**: "the ad from day index 2 on". It is 5 (day 6).
- **`systems/01` (soft-opening paragraph)**: "`DemoRunning` (chapter 2's demo only)". With the switch off it is also true for the Day 0 demo. The Day 0 text says "every apple off the tree"; it is one apple since 30 Nov.
- **`Docs/TODO.md`**:
  - "Now" still has 2026.11.24 in review.
  - Line 84: "no ad before day 3".
- **`Docs/tools/report_page/mechanisms.html`**: not reread here. Check the star bonus, Daily Treats amounts, first ad day and candy cap against the lines above.
- **`Docs/architecture.md`**: still right at its level of detail (flow, `FirstAdDay` pointer). There is no row for `KitchenDecor`, `DayBoard`, `NightLight`, `Money` or `DayEndPreview`, which is now the live day-end card, not a preview.
- **Code comments that mislead:**
  - `DayEndPreview.cs` header says "Off in the game"; it is the live card (`PreviewStyle = 5`).
  - `DailyTreats.PreviewStyle = 3` is also live.
  - The `KitchenArrange.cs` reset comment says "the game's own places, which never are [red]", which C1 contradicts.
