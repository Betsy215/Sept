# 07 Identifier reference

Last verified against the code: 26 November 2026; foods, shop cards and chapter 3 strings updated to branch
`worktree-recipe-flow` (the chapter 3 release) on 21 December 2026; chapter 3's cards on 23 December 2026. Strings that are matched across scripts, scenes and
the save.
Grep the whole project (scripts **and** `Assets/Scenes/*.unity`) before changing any of them. Tunable numbers are on
the report's Mechanisms page.
(The October 2026 version, with scene line numbers and animator tables, is in `Docs/history/systems_2026-10/`.)

## Foods

`ServeableItem.foodType` on the table, `OrderSystem.availableFoods`, the `ScoreManager` points table,
`SessionData.purchasedFoodItems` / `enabledFoodItems`, shop card `itemName`, `KitchenFoodGate.associatedFoodType`,
`SessionManager.FoodStation` / `FoodChapter` / `UnlockChapter`, sticker and cookie picture names.

| String | Station (`FoodStation`) | Chapter rule | Kitchen source |
| --- | --- | --- | --- |
| `Bread` | Oven | chapter 1 only (since 18 December 2026); owned from the start | oven |
| `Coffee` | Machine | chapter 1 only (`FoodChapter`); owned from the start; chapter 1's fixed food | table machine, beans from the kitchen bags |
| `Apple` | Counter | chapter 1 only; owned from the start | apple tree |
| `Juice` | Counter | chapters 1 and 2; recipe of chapter 1 day 2 (`RecipeDays`) | juice in the kitchen |
| `Choux`, `Cake` | Oven | chapters 1 and 2; recipes of chapter 1 days 5 and 8 | oven, then `KitchenFlow` |
| `Cookies` | Oven | recipe of chapter 2 day 6, then plays in chapters 1 and 2; the only active food on a chapter 3 day (its ovens feed `Chapter3Proto`) | oven |
| `Coconut` | Counter | chapter 2 only; recipe of chapter 2 day 3 | palm in the chapter 2 kitchen |
| `IceCream` | Machine | chapter 2 only; chapter 2's fixed food; recipe of chapter 2 day 1 | table station, wells refilled by the blender |

The live game (up to 2026.12.17) sold Apple-to-Coconut as shop cards; on the branch they come with their day.

The points table also holds `Melon`, `Pie`, `Mont Blanc` and `Log Cake`, which no playable item uses; a `Melon`
object exists in GameSceneOne.

## Customers

`SessionData.purchasedCharacters` against the prefab name with "Customer" and "Prefab" removed:
`Girl`, `Boy`, `Kid` (owned from the start), `Grandma`, `Businessman` (given by day since 24 December 2026:
`SessionManager.CustomersByDay` / `CustomerDays`, card key `Who:<name>`), `Chef`, `Yoga` (shop cards).

## Upgrades, decor, star items

| Kind | Strings | Where kept |
| --- | --- | --- |
| Upgrade levels (`upgradeFoodType`) | `Coffee`, `CoffeeMachine`, `Oven` (ovens owned, 1 to 3), `IceCream` (2 = four flavours, granted on chapter 2 day 8 as `IceCreamUpgrade`, `UpgradeDays`) | `foodUpgradeKeys` / `foodUpgradeValues` |
| Kitchen decorations, chapter 3 cards | `KDecorTop`, `KDecorRail`, `KDecorShelf`, `KDecorRug` (`KitchenDecor`); `C3ShopBoard`, `C3ShopMug`, `C3ShopOven` (the third oven), `C3ShopSheet`; the shelf pieces `C3DecoGlobe`, `C3DecoDolls` (`CabinDecor`, 27 December 2026); no longer sold, kept for old saves: `C3ShopPot`, `C3ShopMilk`, `C3ShopPlate` (`CookieShop`, `Is` = starts with `C3Shop`); cabin decorations, not in the game yet (no art): `C3DecoWreath`, `C3DecoStockings`, `C3DecoDolls`, `C3DecoGlobe`, `C3DecoVillage`, `C3DecoCat`, `C3DecoTree`, `C3DecoStove` (`CabinDecor`, `Is` = starts with `C3Deco`) | `kitchenDecor` (looks only, no patience); `C3ShopOven` also sets the `Oven` level to 3 |
| Decor | `PotGreen`, `PotFlowers` (`DecorGate.decorName`) | `purchasedDecor` |
| Candies | card `Candies` (type Decor, never recorded as decor) | `candies` |
| Star items | `StarYoga` (`YogaHire.ItemName`), `StarKitchen` (`KitchenSpeed.ItemName`), `StarChef` (locked), `StarTable` (the cabin's second table; locked until chapter 3 is open) | `starItems` |

## Shop cards

Scene cards (GameObject name; `itemName` where it differs): `Apple`, `Juice`, `Choux`, `Cake`, `Cookies`, `Coconut`,
`Grandma`, `Chef`, `Yoga`, `Businessman`, `PotGreen`, `PotFlowers`, `Candies`, `CoffeeUpgrade` and
`CoffeeMachineUpgrade` (both `itemName` `Upgrade`), `OvenUpgrade`, `IceCreamUpgrade`.
Runtime cards (`ShopManager`): `RemoveAds`, `DollarStars`, `CoinStar`, the star items above, the four kitchen
decorations and chapter 3's `C3Shop*` cards that are sold (`CookieShop.Sold`). On the branch `ShopManager.RemovedCards` drops the recipe cards
(`Apple`, `Juice`, `Choux`, `Cake`, `Cookies`, `Coconut`) and `IceCreamUpgrade`; their scene objects stay.
A name that starts with `Star` puts a card on the star tab. NEW-tag and book keys are
`<ItemType>:<itemName or upgradeFoodType>` (`ShopManager.KeyOf`), e.g. `Food:Juice`, `Upgrade:Oven`.
Cookie pictures: `Resources/Cookies/<GameObject name>` (falling back to `itemName`).

## Recipe and chapter 3 strings (branch)

- Recipe keys = food strings above, plus `IceCreamUpgrade`; shown ones are saved in `SessionData.recipeCardsSeen`.
  Card names in `RecipeCard.Names`, pictures `Resources/UI/icons/<key>`.
- Chapter 3 cards (not saved): `C3:<shape>_<steps>` ("NEW COOKIE!", picture `Resources/Chapter3/cookies/<shape>_<steps>`)
  and `C3:cocoa` ("NEW RECIPE!", `Chapter3/proto/mug_full`).
- Cookie shapes `tree`, `mitten`, `man`, `cabin`; step digits 0-6 = creams white, chocolate, red, green, blue, pink,
  yellow; `j` = jar (`Chapter3Proto.Designs`).
- Customer pictures: `Resources/Customers/Winter/<Name>_neutral|_happy`, `Winter/Sit/<Name>_rest|_bite`.

## Journal pages (`SessionManager.Journal*`)

`open`, `star3`, `icecream`, `cake`, `choux`, `machine`, `kitchen`; stored as `id|day`.

## PlayerPrefs keys

| Key | Owner | Holds |
| --- | --- | --- |
| `FoodTruckSession` | `SessionManager` | The save (JSON `SessionData`) |
| `FoodTruckHighScore` | `SessionManager` | High score (float) |
| `GlobalAudioState`, `GlobalMusicState` | `SettingsButtonsController` | Sound and music switches |
| `ftc_ads_removed` | `RemoveAds` | Remove Ads owned |
| `ftc_starpack_done` | `RemoveAdsStore` | Last 20 paid 15 Stars transaction ids, `|`-separated |
| `ftc.daily.last`, `ftc.daily.streak`, `ftc.daily.pending` | `DailyTreats` | Last collect date, row day, coins waiting for Continue / new game |
| `ftc_shop_seen_<card>`, `ftc_shop_seen_init` | `ShopFlourish` | NEW tags already seen |
| `ftc.rating.asked` | `RatingPrompt` | The rating popup was asked for |

A new game replaces `FoodTruckSession` only; every other key survives it.

## Scenes, layers, external ids

- Scenes: `MainMenu`, `Map` (`MapScreen.SceneName`), `GameSceneOne` (`TutorialDirector.GameScene`), `Shop`,
  `KitchenScene` (`KitchenSceneManager.kitchenSceneName`). Scene names are passed as strings.
- Layer `Kitchen`: everything tappable in the kitchen; other colliders are disabled while it is open.
- Unity Ads: game id `6074412` (`AdsInitializer._iOSGameId`), units `Interstitial_iOS`, `Rewarded_iOS`.
- IAP products: `com.BetzzzGame.FoodTruckCafe.removeads`, `com.BetzzzGame.FoodTruckCafe.stars15`.
- App Store id `6755611355` (`UpdateGate.AppId`).
- Analytics event and parameter names: `systems/09`.
- Oven state keys: `"Oven:<parent name>/<object name>"` (`OvenKitchenBase`).

## Methods called from scene files

Shop.unity buttons: `ShopManager.LoadNextGameLevel`, `ConfirmPurchase`, `CancelPurchase`. Animation events in
`Assets/Animation/Clips/*.anim` (methods found by name): `CoffeeMachine.OnFinish1Cup`, `OnFinish2Cup`,
`CompleteBrewing` (the brew clips) and `CustomerController.OnReachedServicePoint` (a walk clip). Serialized field
names on MonoBehaviours are wired in scenes and prefabs: add fields, never rename.
