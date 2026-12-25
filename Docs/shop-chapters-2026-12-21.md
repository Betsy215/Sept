# Shop cards by chapter (table brought up to date 24 December 2026)

Owner, 21 December 2026: "double check the shop items before we release. Make sure the items that are not usable in a
chapter getting locked, but I want to list all of them ... you need to decide for me."

Rule (branch `worktree-recipe-flow`, `ShopManager.UsableChapters` / `ChapterLockReason`): every card is listed in
every chapter. A card whose item does nothing in the chapter being played (`SessionManager.CurrentChapter`) wears the
shop's lock and grey picture. It cannot be
bought there (the lock shows no words since 23 December 2026, and a tap says nothing), it sorts after the chapter's own cards, and it gets
no NEW tag until its chapter. What stays as before: cards removed for good (`RemovedCards`), the $ cards only while
the App Store offers them, candies only after day 3, the yoga hire locked until she is a customer, the chef
"Coming soon", owned things in the book.

What a chapter 3 day is (checked in code): the cookie cafe (`Chapter3Proto`) in GameSceneOne with the truck's table,
customers and order system off. Its customers are all seven whoever is hired, tips have no multiplier, there are no
waiting bars, no candy jar, no night light (`NightLight` is not added), no hired yoga lady. The kitchen is the game's
`KitchenScene`: its owned ovens bake the cookies (`OvenAssigner`, `SessionManager.OvensOwned`), bake times use
`KitchenSpeed.Factor`, and `KitchenDecor.Apply` shows the bought kitchen decorations.

## Coins tab

| Card (itemName) | Price | Works in | Why |
| --- | --- | --- | --- |
| Candies | $ 90 | 1, 2 | The jar on the table calms a waiting customer; chapter 3 has no table and no waiting bars |
| Yoga (customer) | $ 130 | 1, 2 | Adds her to the truck's customers (`CustomerManager`); chapter 3 has everyone anyway |
| Kitchen decoration, rug (KDecorRug) | $ 140 | 1, 2, 3 | Shown in the game's kitchen, which chapter 3 uses |
| Extra cup (Upgrade, Coffee) | $ 160 | 1 | Coffee is a chapter 1 food (`FoodChapter`); was hidden outside chapter 1 |
| Small plant (PotGreen) | $ 180 | 1, 2 | Customer patience +15 % and a pot on the table; neither in chapter 3 |
| Extra mug (C3ShopMug) | $ 100 | 3 | A second red mug, and $ 1 more tip from a guest who had a cocoa |
| Big decorating tray (C3ShopBoard) | $ 150 | 3 | Two cookies on the board at once |
| Big baking sheet (C3ShopSheet) | $ 150 | 3 | Six cookies a batch in chapter 3 |
| Orange wreath (C3DecoWreath) | $ 120 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Stockings (C3DecoStockings) | $ 120 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Winter dolls (C3DecoDolls) | $ 140 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Snow globe (C3DecoGlobe) | $ 160 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Snowy village (C3DecoVillage) | $ 180 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Sleepy cat (C3DecoCat) | $ 240 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Christmas tree (C3DecoTree) | $ 260 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Cabin stove (C3DecoStove) | $ 300 | 3 | Looks only, in the cabin (`CabinDecor`, 24 December 2026) |
| Kitchen decoration, top (KDecorTop) | $ 230 | 1, 2, 3 | As the rug |
| Grandma | $ 240 | 1, 2 | Truck customer, tips double; chapter 3 tips have no multiplier |
| Second oven (Upgrade, Oven), Third oven (C3ShopOven, after the second) | $ 240 each | 1, 2, 3 | More ovens in the game's kitchen; chapter 3 bakes cookies in them |
| Coffee machine (Upgrade, CoffeeMachine) | $ 260 | 1 | The machine stands only with the coffee (`LevelManager`); was on sale in chapter 2 with no use there |
| Kitchen decoration, rail (KDecorRail) | $ 260 | 1, 2, 3 | As the rug |
| Chef (customer) | $ 290 | 1, 2 | Truck customer, tips double |
| Kitchen decoration, shelf (KDecorShelf) | $ 300 | 1, 2, 3 | As the rug |
| Flower pot (PotFlowers) | $ 360 | 1, 2 | As the small plant |
| Businessman (customer) | $ 540 | 1, 2 | Truck customer, tips triple |
| 1 star (CoinStar) | $ 700 | all | Stars are one purse |

## Stars tab

| Card | Price | Works in | Why |
| --- | --- | --- | --- |
| Night Light (StarLight) | 3 stars | 1, 2 | Hangs over the truck's table at night; not built on a chapter 3 day (its notes name fairy lights for chapter 3, not made yet) |
| Yoga lady hire (StarYoga) | 15 stars | 1, 2 | Calms the truck's waiting customers (`YogaHire.StartDay` does not run in chapter 3); still locked until she is a customer |
| Kitchen upgrade (StarKitchen) | 15 stars | 1, 2, 3 | Every kitchen wait shorter, chapter 3's ovens too |
| Chef hire (StarChef) | 20 stars | none yet | "Coming soon" lock, as before |
| Dining table (StarTable) | 12 stars | 3 | The cabin's second table; opens with chapter 3 |

## $ tab

| Card | Price | Works in | Why |
| --- | --- | --- | --- |
| 15 stars (DollarStars) | store price | all | While the App Store offers it, as before |
| Remove ads (RemoveAds) | store price | all | While the App Store offers it, as before |

## Not in the shop (unchanged)

Apple ($ 100), Juice ($ 70), Choux ($ 270), Cake ($ 330), Cookies ($ 240), Coconut ($ 290), Two more flavours
(IceCreamUpgrade, $ 360): the recipes come with their day, the big ice cream station with chapter 2's day 8
(`RemovedCards`).

## Notes

- `CurrentChapter` is the chapter of the next day to play (`currentLevel`). In the shop after a chapter's last day it
  is already the next chapter when that chapter is open; a locked next chapter keeps `currentLevel` on the finished
  chapter's last day (`SessionManager.OnLevelCompleted`, 21 December 2026), so the shop reads the finished chapter.
- To make a card work in another chapter later (the night light's fairy lights in chapter 3, or hired customers in
  the cookie cafe), change its line in `ShopManager.UsableChapters`.
