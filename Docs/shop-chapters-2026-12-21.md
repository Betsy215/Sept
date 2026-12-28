# Shop cards by chapter (table brought up to date 24 December 2026)

> **Prices on the branch since 27 December 2026 (not live), from the balance of the 20-day chapters
> (`Docs/balance-20-days.md`):** the old cards keep their prices (a raise of a third was tried and dropped); new in chapter 2: Faster waffles 240, Bigger batch 280 (`Chapter2Shop`; locked with
> chapter 2, the batch until the cookies come after day 5; kept in `kitchenDecor`, so they add no patience). Stars: yoga lady
> 25, kitchen upgrade 25, dining table 20, night light 5, a door 25. The tables below hold the live prices where they differ.

Owner, 21 December 2026: "double check the shop items before we release. Make sure the items that are not usable in a
chapter getting locked, but I want to list all of them ... you need to decide for me."

**Changed 27 December 2026** (owner: "don;t forget to lock shop item if that chapter is not unlocked yet, if unlcoked, let's allow
purchase, even if player is not at that chapter right now", "because they can buy and use when they go back"): a card
is locked only while NONE of the chapters it works in is open (`SessionManager.IsChapterOpen`); the chapter being
played no longer counts. Chapter 1 is always open, so only chapter 2's and chapter 3's own cards can be locked (today:
the cookie cafe's cards and the cabin's decorations until chapter 3 is open). A tap on a locked card that reaches the
buy path says "Open Chapter 3 first". The "Works in" column below still says where an item does something. The rule
of 21 December, as it was until then:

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
| Extra cup for ice cream (IceCup; Upgrade, IceCup), since 27 December 2026 | $ 100, then 160, then 220 | 2 | One more glass at the ice cream station with each buy: 3 at the start, 6 at most, then the card is owned. Locked while the next glass has no place (the small station holds four; the wide one comes with day 8) |
| Small plant (PotGreen) | $ 180 | 1, 2 | Customer patience +15 % and a pot on the table; neither in chapter 3 |
| Extra mug (C3ShopMug) | $ 100 | 3 | A second red mug, and $ 1 more tip from a guest who had a cocoa |
| Big decorating tray (C3ShopBoard) | $ 150 | 3 | Two cookies on the board at once |
| Big baking sheet (C3ShopSheet) | $ 150 | 3 | Six cookies a batch in chapter 3 |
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
