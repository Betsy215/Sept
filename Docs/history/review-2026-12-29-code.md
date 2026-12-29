# Code scan, 29 December 2026

The owner, 29 December 2026: "do some code scan and bug hunting, visusal check". The code as sent to Apple (2026.12.28, build 3) was
read by three reviewers (table and kitchen; day flow, saves, money and ads; chapter 3, shop and tutorials). Every finding was then
tried in the editor before and after its fix. The fixes are on the branch and in **no build yet**: they are for the release after
2026.12.28.

## Fixed

| What a player could see | Where | Test in the editor |
|---|---|---|
| Restart tapped in a day's last half second: the old day was saved as done and the **next** day opened (all chapters) | `LevelManager.TryEndDay`, `Chapter3DayDone`: not while `restarting` | guard off: day 3 saved, day 4 opens; guard on: day 3 starts again |
| The app closed under "New recipe!" (or a new customer's card) or its kitchen demo: the card and the demo never came again | `SessionData.cardsWaiting`, `SessionManager.CardsWaitingAt` / `SetCardsWaiting`, `RecipeCard.Prepare` / `Run` | closed under the card and in the demo: both come again; seen to the end: gone |
| Chapter 3: a finished, ordered cookie tapped with a cream still in hand got that cream and was ruined | `Chapter3Proto.TapBoard` (`serve`, `Leads`) | green tree with pink in hand: served; an unfinished mitten still takes the pink |
| Chapter 3: a table wiped as the 110 s ran out paid nothing | `Chapter3Proto.EndDay`, `SeatPay` | wipe with 0.6 s left: $ 5 counted |
| Chapter 3, day 1: a swipe on a note opened the kitchen behind the note | `Chapter3Proto.NoteUp`, `KitchenSwipe.MayListen` | swipe under a note: nothing; guard off: opens |
| Quick wrong taps pushed the ice cream station sideways; quick taps left a well, the candy jar or a chapter 3 tray bigger or off its place; two quick scoops lay on each other | `IceCreamStation` (`shakeRest`, `Pop`, `Fly`), `CandyJar.Pop`, `Chapter3Proto.Shake` | 20 taps 0.05 s apart: place and size unchanged to three digits; three quick scoops lie where three belong |
| Arranging the kitchen with two fingers: the first piece stayed in the air | `KitchenArrange.BeginDrag` | second finger: the first piece is put down |
| Short screens (iPad): the swipe hand and the upgrade hands lay on the tutorial note's words | `TutorialDirector.SwipeHandY`, `ShowArrowsAt` | pictures at iPad, iPhone SE and tall phone size |
| **In the live version, on every device:** the shop's stars tab, the star on each price card covered the first digit (from the price-tag change of 28 December, `950bc2fd`; found in the pictures, not in the code) | `ShopCase.DressCard`: a star price keeps the room on its left | the tab opened twice at phone, iPhone SE and iPad size: every price clear |

## Read as a bug, and not one

- An iPad picture with the shop's title over the journal and the lower buttons half under the case: the shop had been laid out at iPhone SE size and was
  then photographed at iPad size. Opened at iPad size it is right, and the app is full screen only, so a player never sees it.
- Chapter 3 days 7, 9 and 10 without their "New cookie!" card in the pictures: the test script had left day 4 while a card was up, and `RecipeCard.Running`
  stayed true (chapter 3 days do not pass `RecipeCard.Prepare`, which clears it). A player cannot leave there: the card covers the pause button, the
  kitchen lesson has none, and closing the app clears it. The robot, which plays like a player, got every card. Nothing changed.
- "A bake finishes twice when the kitchen is reopened", because the oven's timer has a `/` in its name and `GameObject.Find` would
  read it as a path. In the editor `Find` does find it: one timer per oven, one batch per bake. Nothing changed.

## Left open

- A Daily Treats ad (and the shop's coin video) that never reports its end keeps its card waiting; only the between-days ad has the
  90 s way out of 10 December 2026.
- Pause, then Home in a day's last half second: the day counts as done without its end card; nothing is lost.
- `YogaGlow`, `KitchenWindow` and `StationGroup`, which the reviewers left out, were read afterwards: nothing found.
