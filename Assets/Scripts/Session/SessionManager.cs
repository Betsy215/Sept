using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[Serializable]
public class SessionData
{
    public float totalScore;
    public int currentLevel;
    public int levelsCompleted;
    public DateTime sessionStartTime;
    public bool isActive;

    public List<string> purchasedFoodItems;
    public List<string> purchasedCharacters;
    public List<string> purchasedDecor;        // table decorations (new field, 16 October; old saves get an empty list)
    // The kitchen's decorations (owner, 29 November 2026: sold in the coin shop, shown in the kitchen once bought;
    // KitchenDecor). Looks only: not in purchasedDecor, which is counted for patience. kitchenDecorVersion 0 = a save
    // from before they were sold: it keeps all of them, once (SessionManager load); a new game starts with none.
    public List<string> kitchenDecor;
    public int kitchenDecorVersion;
    // 0 = a save from before 18 December 2026 (chapters of 12 and 16 days, recipes bought in the shop); 1 = chapters of
    // 10 days, recipes come with their day (SessionManager.MigrateToRecipeFlow runs once on an older save)
    public int flowVersion;
    // 0 = a save from before 20 December 2026 (food prices, star bonus 10 / 30 / 60); 1 = tips and a day's pay
    // (SessionManager.MigrateToDayPay runs once on an older save)
    public int payVersion;
    // 0 = chapters of 10 days (7 + 3); 1 = chapters of 12 days (10 + 2), 21 December 2026 (SessionManager.MigrateToTwelveDays)
    public int daysVersion;                    // 2 = chapters of 20 days (18 + 2 star days), 27 December 2026 (SessionManager.MigrateToTwentyDays)
    public List<int> starDayGifts;             // star days (day indexes) whose one gift star was given at their first opening on the map (27 December 2026)
    // 0 = a save from before 27 December 2026, when finishing a chapter opened the next one for nothing; 1 = a chapter
    // opens only when it is paid for (SessionManager.KeepOpenChapters runs once on an older save)
    public int openVersion;
    // 0 = a save from before the ice cream glasses were sold (27 December 2026: three at the start, the rest in the shop);
    // 1 = glasses are bought (SessionManager.KeepIceCreamCups runs once on an older save)
    public int cupsVersion;
    public List<string> recipeCardsSeen;       // recipes whose "New recipe!" card was shown (RecipeCard)
    public List<string> cardsWaiting;          // "day index|card": lined up for that day and not shown to the end yet (29 December 2026); null in older saves
    public int candies;                        // candies in the table's jar (owner, 26 October 2026; old saves start at 0)
    public bool candyGiftSeen;                 // day 3's two candies and the jar's arrival were shown (24 November 2026)
    // Menu book (owner, 14 October 2026): bought foods the player has switched on. A food is in play only when it is
    // bought AND on. Null in saves from before the book: LoadSession fills it with every bought food.
    public List<string> enabledFoodItems;

    // True once the player has watched (or skipped past) the Level 0 tutorial for this game
    public bool tutorialSeen;
    public bool tutorial2Seen;                 // the chapter 2 first-day tutorial (26 October 2026; old saves: false)
    public bool chapter2GiftSeen;              // the fourth patience flower's reward card, before that tutorial (21 November 2026; old saves: false)
    // The first arrangement's hint: the hand moving an item, on the table and in the kitchen (owner, 18 November 2026:
    // "only for tutorial, handle the same way as other things in tutorial"). Old saves: false, so they see it once.
    public bool arrangeTutorialSeen;
    // The menu book's first-time lesson (owner, 26 November 2026: "You can remove or add items to today's menu", a sticker
    // taken off and put back). Old saves: false, but MenuTutorialDue also wants a player who has not met the menu yet.
    public bool menuTutorialSeen;
    // One-time lessons by id (DayLessons, 3 December 2026: a lesson is shown once and its id kept here, so a new lesson
    // needs no new field). Null in older saves: nothing seen yet.
    public List<string> lessonsSeen;
    // "NEW" labels (owner, 18 November 2026). Keys are "Food:Juice", "Decor:PotFlowers", "Upgrade:Oven" ... (ShopManager.KeyOf).
    public List<string> newThings;             // bought since the last day started: labelled in the arrangement, table and kitchen
    public List<string> newInBook;             // bought since the cookie book was last opened: labelled on the book and inside it
    public List<string> journal;               // the journal's pages in the order they were earned: "id|day" (day 0 = not known)
    public List<string> journalNew;            // pages earned since the journal was last opened
    public bool journalFilled;                 // a save from before the journal has been given the pages it had already earned
    public List<string> journalShown;          // new pages that have already shown themselves in the shop (once each)
    // JsonUtility cannot serialize a Dictionary, so upgrade levels are mirrored
    // into two parallel lists around every save and load (see Sync methods).
    [NonSerialized] public Dictionary<string, int> foodUpgradeLevels;
    public List<string> foodUpgradeKeys;
    public List<int> foodUpgradeValues;

    [Serializable]
    public class FoodItemPosition
    {
        public int chapter;   // only used in otherTables
        public string foodType;
        public float x, y; // Only X and Y for 2D game

        public FoodItemPosition(string type, Vector3 position)
        {
            foodType = type;
            x = position.x;
            y = position.y;
        }

        public Vector3 ToVector3(float originalZ)
        {
            return new Vector3(x, y, originalZ);
        }
    }

    public List<FoodItemPosition> savedFoodPositions;
    // the tables of the chapters not being played, each entry with its chapter; savedFoodPositions is the table of
    // foodPlacesChapter (0 in saves from before 25 December 2026). SessionManager.TakeTableOf swaps them
    public List<FoodItemPosition> otherTables; public int foodPlacesChapter;
    // Where the player dragged each sticker on the menu paper (owner, 14 October 2026); null in older saves
    public List<FoodItemPosition> menuStickerPositions;

    // Map (10 October): best stars per day (index = day - 1) and the days whose one-time
    // three-star bonus has been paid. Missing (null) in sessions saved before the map.
    public List<int> levelStars;
    public List<int> starBonusPaidDays;
    // The star bonus already paid per day (index = day - 1), since the bonus is paid for every star count (26 November
    // 2026). Null or short in older saves; a day in starBonusPaidDays had the old three-star bonus and counts as fully paid.
    public List<int> starBonusPaid;
    // Days finished in each chapter (index = chapter - 1), since chapter 2 opens after day 9 (20 November 2026) and
    // the chapters can be played side by side. levelsCompleted stays the unbroken run of finished days from day 1;
    // a chapter's count is the larger of the two (older saves have only the run).
    public List<int> chapterDone;
    public bool chapter2Claimed;   // day 9's star was taken on the map: chapter 2 is open
    public bool chapter3Claimed;   // chapter 3 was opened on the game map (test builds only so far, 21 December 2026)
    public bool day9StarGiven;     // day 9's star came on its gift card when day 9 was reached (24 November 2026)
    public bool chapter2StarGiven; // chapter 2's star day (day 6) gave its star on the gift card (29 November 2026)
    public bool chapter2MapSeen;   // chapter 2's map page had its first-time welcome (24 November 2026)
    public bool mapWelcomeSeen;    // the game map's welcome note was read (24 December 2026; false in older saves, who never see it: MapWelcomeDue)
    public List<int> chaptersVisited;   // chapters whose day map was opened once: its ad came then (24 December 2026); null in older saves
    public int mapChapter;         // the chapter (from 1) whose day map was opened last: another one brings an ad (25 December 2026); 0 in older saves
    public List<string> kitchenAutoPlaced;   // kitchen pieces that had their one look for a place on the table (review, 24 November 2026)
    // Chapters whose three bonus days were revealed on the map (24 November 2026); null in older saves
    public List<int> bonusShown;
    // The star shop (14 November 2026): what was bought with stars, and how many stars that took. The stars a player
    // can spend are the stars earned minus these; the days keep their stars on the map.
    public List<string> starItems;
    public int starsSpent;
    // Stars bought with money (the star pack, 15 November 2026). Only for spending: the days keep the stars they earned.
    public int starsBought;
    // Stars handed out by the "Chapter 2 test" button of test builds (15 November 2026). Only for spending; a new game drops them.
    public int starsGranted;
    // The test builds' $ 1000 was given to this game (SessionManager.GiveTestMoney, 23 December 2026). Never set by a store build.
    public bool testMoneyGiven;
    // Stars bought with coins in the shop (owner, 19 November 2026: "allow conversion between coins to star ... use 999
    // coin"). Only for spending, like the others; coins belong to one game, so a new game drops them.
    public int starsFromCoins;
    // Where the player put the pull handles on their edges (15 November 2026): world heights, used only when set.
    // The kitchen's movable pieces (owner, 16 November 2026): each piece's foot as a share of the kitchen picture; null in older saves
    public List<FoodItemPosition> kitchenPlaces;
    public List<FoodItemPosition> otherKitchens; public int kitchenChapter;   // the other chapters' kitchens, as otherTables (25 December 2026)
    public int kitchenLayout;   // KitchenArrange.LayoutVersion the places were kept under
    public float handleTableY, handleKitchenY;
    public bool handleTableSet, handleKitchenSet;

    public SessionData()
    {
        totalScore = 0;
        currentLevel = 0;
        levelsCompleted = 0;
        sessionStartTime = DateTime.Now;
        isActive = true;

        purchasedFoodItems = new List<string> { "Bread", "Coffee", "Apple" };   // three foods from the start (owner, 25 October 2026: apple, bread, coffee; no Apple card in the shop)
        enabledFoodItems = new List<string> { "Bread", "Coffee", "Apple" };   // all three on the menu from the start (owner, 25 October night: no apple on the table in build 12)
        foodUpgradeLevels = new Dictionary<string, int>()
        {
            { "Coffee", 1 },
            { "CoffeeMachine", 1 },
            { "Oven", 1 }          // ovens are bought (owner, 25 October 2026): one at the start, the shop sells the second and third
        };
        purchasedCharacters = new List<string> { "Girl", "Boy", "Kid" };
        purchasedDecor = new List<string>();
        savedFoodPositions = new List<FoodItemPosition>();
        levelStars = new List<int>();
        starBonusPaidDays = new List<int>();
        starBonusPaid = new List<int>();
        SyncUpgradesToLists();
    }

    /// Copy the upgrade dictionary into the serializable lists. Call before saving.
    public void SyncUpgradesToLists()
    {
        foodUpgradeKeys = new List<string>();
        foodUpgradeValues = new List<int>();
        if (foodUpgradeLevels == null) return;
        foreach (var kv in foodUpgradeLevels)
        {
            foodUpgradeKeys.Add(kv.Key);
            foodUpgradeValues.Add(kv.Value);
        }
    }

    /// Rebuild the upgrade dictionary from the serialized lists. Call after loading.
    public void SyncUpgradesFromLists()
    {
        foodUpgradeLevels = new Dictionary<string, int>();
        if (foodUpgradeKeys != null && foodUpgradeValues != null)
        {
            var n = Math.Min(foodUpgradeKeys.Count, foodUpgradeValues.Count);
            for (var i = 0; i < n; i++) foodUpgradeLevels[foodUpgradeKeys[i]] = foodUpgradeValues[i];
        }

        // Defaults for sessions saved before upgrades were persisted
        if (!foodUpgradeLevels.ContainsKey("Coffee")) foodUpgradeLevels["Coffee"] = 1;
        if (!foodUpgradeLevels.ContainsKey("CoffeeMachine")) foodUpgradeLevels["CoffeeMachine"] = 1;
    }
}

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance { get; private set; }

    [Header("References (Auto-found in game scene)")] [SerializeField]
    private ScoreManager scoreManager;

    [SerializeField] private LevelManager levelManager;

    [Header("Shop Configuration")] [Tooltip("Total number of food items available in the shop")]
    public int totalFoodItems = 7;   // Bread, Coffee, Juice, Apple, Choux, Cake, Cookies (back on 14 October)

    [Tooltip("Total number of characters available in the shop")]
    public int totalCharacters = 7; // Girl, Boy, Kid (default) + Grandma, Businessman (by day, CustomerDays) + Chef, Yoga (shop)

    // Session data
    private SessionData currentSession;
    private const string SESSION_SAVE_KEY = "FoodTruckSession";
    private const string HIGH_SCORE_KEY = "FoodTruckHighScore";

    // Events for UI updates
    public Action<float> OnTotalScoreChanged;
    public Action OnSessionCompleted;
    public Action<string> OnFoodItemPurchased;

    private void Awake()
    {
        Debug.Log($"=== SessionManager Awake() in scene: {SceneManager.GetActiveScene().name} ===");

        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("✅ SessionManager created and set to DontDestroyOnLoad");

            // Auto-load any existing session
            InitializeSession();

            // If we loaded an active session, log it
            if (HasActiveSession())
                Debug.Log(
                    $"📱 Loaded existing session - Score: {GetTotalScore()}, Level: {GetCurrentLevelIndex() + 1}");
            else
                Debug.Log("📱 No existing session found - ready for new session");
        }
        else
        {
            Debug.Log("SessionManager already exists, destroying duplicate");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Try to find references in current scene (useful when loading into game scene)
        FindGameReferences();
    }

    private float scoreAtLevelStart = 0f;

    public void SnapshotScoreBeforeLevel()
    {
        scoreAtLevelStart = currentSession.totalScore;
        Debug.Log($"Score snapshot taken: {scoreAtLevelStart}");
    }

    public void RestoreScoreToSnapshot()
    {
        if (currentSession != null)
        {
            currentSession.totalScore = scoreAtLevelStart;
            SaveSession();
            OnTotalScoreChanged?.Invoke(currentSession.totalScore);
            Debug.Log($"Score restored to: {scoreAtLevelStart}");
        }
    }

    // NEW: Method to find game components when entering game scene
    public void FindGameReferences()
    {
        if (scoreManager == null)
        {
            scoreManager = FindObjectOfType<ScoreManager>();
            if (scoreManager != null)
                Debug.Log("ScoreManager reference found");
        }

        if (levelManager == null)
        {
            levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
                Debug.Log("LevelManager reference found");
        }
    }

    /// Chapter-only foods (owner, 16 October): a food listed here belongs to one chapter. It is in the shop only in
    /// that chapter and on the table only on that chapter's days; on another chapter's days it waits greyed in the
    /// menu's carousel and comes back by itself. A food not listed is common to every chapter. The apple is chapter
    /// 1's own, and so is the coffee (owner, 16 October); the coconut drink and the ice cream are chapter 2's. The sticker paper's colour says which
    /// (MenuBook.PaperColour). Cookies were held back on 13 October and are a plain chapter 1 buy since 14 October.
    public static readonly Dictionary<string, int> FoodChapter = new Dictionary<string, int>
    {
        { "Apple", 1 }, { "Coffee", 1 }, { "Bread", 1 },   // Bread too since 18 December 2026 (owner: "bread, coffee, apples - make these three only for chapter 1")
        { "IceCream", 2 }, { "Coconut", 2 }   // Coconut: bought with chapter 2 (UnlockChapter) and, since only the chapter 2 kitchen has the palm to pick from, played on chapter 2 days only (21 October)
    };
    public static readonly string[] HeldBackFoods = { };   // kept for older callers; FoodChapter decides
    /// 0 for a common food, else the one chapter it belongs to.
    public static int ChapterOfFood(string foodType) =>
        foodType != null && FoodChapter.TryGetValue(foodType, out var chapter) ? chapter : 0;
    /// May this food be sold and played today? Common foods always; a chapter-only food on its own chapter's days.
    public static bool IsFoodInSeason(string foodType) { var c = ChapterOfFood(foodType); return c == 0 || c == CurrentChapter; }
    /// Not for sale and not on the table today (the shop and the kitchen hide it).
    public static bool IsHeldBack(string foodType) => foodType != null && !IsFoodInSeason(foodType);

    /// Foods that appear in the shop with a lock until the player has started their chapter (owner, 16 October):
    /// Cookies and Coconut open with chapter 2, and once bought they play in any chapter.
    public static readonly Dictionary<string, int> UnlockChapter = new Dictionary<string, int> { { "Cookies", 2 }, { "Coconut", 2 } };
    /// The highest chapter with a day played, never past Chapter.Count
    public static int ChaptersStarted => Mathf.Clamp(Instance != null && Chapter.Count >= 3 && Instance.DaysDoneIn(3) > 0 ? 3 : Instance != null && Instance.DaysDoneIn(2) > 0 ? 2 : 1, 1, Mathf.Max(1, Chapter.Count));
    /// Chapter 2 opens once day 9 is finished (owner, 20 November 2026: "I want chapter to be unlocked when day 9 is
    /// finished in chapter 1"); it opens on the map, when day 9's star is taken (ClaimChapter2); the shop's chapter locks follow. Days 10 to 12 stay playable.
    /// After day 7 since 18 December 2026 (chapters of 7 + 3 days): the last main day. The names below still say "day 9".
    public const int Chapter2OpensAfterDays = 10;   // the last main day: 10 since 21 December 2026 (chapters of 10 + 2 days)
    /// Whether a chapter is open (21 December 2026: chapters 2 and 3 cost the same stars and open in either order,
    /// owner: "chapter 2 and chapter 3 uses the same star amount to unlock so player can choose which chapter to
    /// unlock"). Chapter 1 always; another once its stars and coins were paid (or a test build opened it), or once one of its
    /// days was played. Finishing the chapter before no longer opens it for nothing (owner, 27 December 2026: "chapters
    /// always needs to be unlocked with star and coins, besides chapter 1"). Nobody is stuck: a finished day can be played
    /// again for its better stars and all its tips, a star can be bought for coins and the daily treats give one. The star
    /// shop sells whatever the player can pay (owner, the same day: "don't make the star shop change"). What was open in an older save stays open (KeepOpenChapters).
    public static bool IsChapterOpen(int chapter)
    {
        if (chapter <= 1) return true;
        if (chapter > Chapter.Count) return false;
        var sm = Instance; var s = sm != null ? sm.currentSession : null; if (s == null) return false;
        if (chapter == 2) return s.chapter2Claimed || sm.DaysDoneIn(2) > 0;
        if (chapter == 3) return s.chapter3Claimed || sm.DaysDoneIn(3) > 0;
        return false;
    }
    /// The highest open chapter (older callers; IsChapterOpen asks about one chapter).
    public static int ChaptersOpenMax { get { var n = 1; for (var c = 2; c <= Chapter.Count; c++) if (IsChapterOpen(c)) n = c; return n; } }
    public static int ChaptersOpen => Mathf.Clamp(Mathf.Max(ChaptersStarted, Instance != null && Instance.currentSession != null ? (Instance.currentSession.chapter3Claimed ? 3 : Instance.currentSession.chapter2Claimed ? 2 : 1) : 1), 1, Mathf.Max(1, Chapter.Count));
    /// Day 9 is finished and its star has not been taken on the map yet: the map plays the little scene that opens
    /// chapter 2 (owner, 20 November 2026: a tap on day 9, "a star show up and flies up (reward player a star ...), and
    /// then the trucks icon drives along the dot line, to the arrow, unlocks chapter 2").
    /// Whoever has finished day 9 gets the star, however they got there (owner, 23 November 2026: "we should give player
    /// who reaches day 9 a star however they reach it"): also a player who played on to day 12 without tapping day 9, and
    /// a player who was already in chapter 2 before this release. The scene stays due until the star is taken, and the
    /// map opens on chapter 1 while it is (MapScreen.Start). It was lost once chapter 2 had started (ChaptersStarted < 2).
    /// The map has shown this chapter's bonus days appearing (owner, 24 November 2026: the last three days of a chapter
    /// are hidden at first and appear, with an animation, once the day before them is reached).
    public bool BonusShown(int chapter) => currentSession != null && currentSession.bonusShown != null && currentSession.bonusShown.Contains(chapter);
    public void MarkBonusShown(int chapter)
    {
        if (currentSession == null) return;
        if (currentSession.bonusShown == null) currentSession.bonusShown = new List<int>();
        if (!currentSession.bonusShown.Contains(chapter)) { currentSession.bonusShown.Add(chapter); SaveSession(); }
    }
    /// Day 9 reached (day 8 done) and its star not given yet (owner, 24 November 2026: "after finish day 8, day 9 should
    /// give a star automatically using the gift card modal"); it used to wait for a tap on day 9 after day 9 was played.
    /// Never since 27 December 2026 (owner: "with the new design, we will remove the gift star on day 10 since 19 and 20
    /// are star(bonus )day"): a chapter's gift stars are its two star days' (StarDayGiftDue). A star already given stays.
    public bool Day9StarDue => false;   // whether chapter 2 is open or not (it opens with stars on the game map since 18 December 2026)

    /// Chapter 2 opens on the game map, with stars (owner, 18 December 2026: "we can add the unlock button on the map
    /// and use stars to unlock chapter instead of waiting for a certain day to be reached in the previous chapter").
    /// The stars are spent like the star shop's.
    /// 15 stars since 21 December 2026, chapter 2 and chapter 3 alike (owner: "the same star amount ... we increased the
    /// days so adjust the prices if you need"; it was 10 and 20). Ten main days bring about 20 to 25 stars with the
    /// day-10 gift star, so one chapter opens near the end of chapter 1 and the other a few days later.
    /// 25 stars since 27 December 2026 (chapters of 20 days hold 62 stars; owner: "The stars looks good, let's do it").
    public const int Chapter2StarPrice = 25;
    public bool CanUnlockChapter2 => CanUnlockChapter(2);
    public bool UnlockChapter2WithStars()
    {
        return UnlockChapterWithStars(2);   // stars and coins, one rule (26 December 2026)
    }
    /// Chapter 3 costs 15 stars on the game map, as chapter 2 does, in either order (21 December 2026 night; it was 20
    /// that afternoon, owner's tick qa.star.a: with a star a day needed to go on, a chapter brings 7 to 10 stars).
    public const int Chapter3StarPrice = 25;
    public static int StarPrice(int chapter) => chapter >= 3 ? Chapter3StarPrice : Chapter2StarPrice;
    /// Coins as well as stars since 26 December 2026 (owner: "use both coin and stars to unlock a new chapter ... for
    /// both chapter 2 and three, and for three, ask for more coins ... not too difficult, but also will help promotes
    /// replay ... Let's just put a number there and put it on the UI"). The owner's numbers of the same evening ("let's do
    /// 500 for unlocking chapter 2 and 1000 for chapter 3"; 300 and 600 before): about two and a half days of chapter 1's
    /// income and five of chapter 2's (Docs/economy-2026-12-23.md, section 12). Always paid since 27 December 2026 (IsChapterOpen).
    public const int Chapter2CoinPrice = 500;
    public const int Chapter3CoinPrice = 1000;
    public static int CoinPrice(int chapter) => chapter >= 3 ? Chapter3CoinPrice : Chapter2CoinPrice;
    /// Whether the chapter is still shut and the player has its stars and its coins.
    public bool CanUnlockChapter(int chapter) => chapter >= 2 && currentSession != null && Chapter.Count >= chapter && !IsChapterOpen(chapter) && StarsAvailable >= StarPrice(chapter) && CanAfford(CoinPrice(chapter));
    public bool UnlockChapterWithStars(int chapter)
    {
        if (!CanUnlockChapter(chapter)) return false;
        if (!DeductScore(CoinPrice(chapter))) return false;   // the coins first: nothing is taken when they do not go
        currentSession.starsSpent += StarPrice(chapter);
        if (chapter == 2) currentSession.chapter2Claimed = true; else currentSession.chapter3Claimed = true;
        SaveSession();
        return true;
    }
    /// Test builds only (MapScreen.TestOpen): chapter 2 opens on the game map without stars (owner, 20 December 2026:
    /// "for this test flight, unlock all of these three chapters for me").
    public void OpenChapter2ForTest()
    {
        if (currentSession == null || currentSession.chapter2Claimed) return;
        currentSession.chapter2Claimed = true; SaveSession();
    }
    /// Test builds only: chapter 3 opens on the game map without a price (it has none yet; 21 December 2026).
    public void OpenChapter3ForTest()
    {
        if (currentSession == null || currentSession.chapter3Claimed) return;
        currentSession.chapter3Claimed = true; SaveSession();
    }
    /// Chapter 2's map page shown for the first time, before any chapter 2 day is played (owner, 24 November 2026)
    public bool Chapter2WelcomeDue => currentSession != null && !currentSession.chapter2MapSeen && DaysDoneIn(2) == 0;
    public bool KitchenAutoPlaced(string piece) => currentSession != null && currentSession.kitchenAutoPlaced != null && currentSession.kitchenAutoPlaced.Contains(piece);
    public void MarkKitchenAutoPlaced(string piece)
    {
        if (currentSession == null || KitchenAutoPlaced(piece)) return;
        if (currentSession.kitchenAutoPlaced == null) currentSession.kitchenAutoPlaced = new List<string>();
        currentSession.kitchenAutoPlaced.Add(piece); SaveSession();
    }
    /// A new game's first look at the game map: the welcome note (owner, 24 December 2026). Not for a game that has
    /// already played a day.
    public bool MapWelcomeDue => currentSession != null && !currentSession.mapWelcomeSeen && GetCurrentLevelIndex() <= 0 && DaysDoneIn(1) == 0;
    /// A chapter opened with stars and coins (or open in an older save) whose day map has not been looked at yet: the one time
    /// an ad comes before it (owner, 24 December 2026: "add an ad when a new chapter is unlocked, and opened up for the
    /// first time ... but just for the first time always"). Never chapter 1, and never a chapter an older save has been in.
    public bool FirstVisitDue(int chapter) => currentSession != null && chapter >= 2 && IsChapterOpen(chapter) && DaysDoneIn(chapter) == 0
        && !(chapter == 2 && currentSession.chapter2MapSeen) && (currentSession.chaptersVisited == null || !currentSession.chaptersVisited.Contains(chapter));
    public void MarkVisited(int chapter)
    {
        if (currentSession == null) return;
        if (currentSession.chaptersVisited == null) currentSession.chaptersVisited = new List<int>();
        if (currentSession.chaptersVisited.Contains(chapter)) return;
        currentSession.chaptersVisited.Add(chapter); SaveSession();
    }
    /// The chapter whose day map was opened last (an older save: the one the player is in). Opening another one is a
    /// switch, and an ad comes before it (owner, 25 December 2026; MapScreen.IsSwitch).
    public int MapChapter => currentSession != null && currentSession.mapChapter > 0 ? currentSession.mapChapter : Chapter.Of(GetCurrentLevelIndex());
    public void SetMapChapter(int chapter) { if (currentSession == null || currentSession.mapChapter == chapter) return; currentSession.mapChapter = chapter; SaveSession(); }
    public void MarkMapWelcomeSeen() { if (currentSession == null || currentSession.mapWelcomeSeen) return; currentSession.mapWelcomeSeen = true; SaveSession(); }
    public void MarkChapter2MapSeen() { if (currentSession == null || currentSession.chapter2MapSeen) return; currentSession.chapter2MapSeen = true; SaveSession(); }
    /// Chapter 2's star day (owner, 29 November 2026: "make day 6 in chapter 2 to be star reward day. Reward 1 star also
    /// make the day icon to be star, same way as day 9 in chapter 1"): one star on the gift card when day 6 of chapter 2 is
    /// reached (day 5 done), or the next time the chapter 2 map is seen by a player who is already past it.
    public const int Chapter2StarDay = 8;   // day 8 since 21 December 2026 (ten main days; day 6 of seven before)
    public bool Chapter2StarDue => false;   // never since 27 December 2026: chapter 2's gift stars are its star days', days 19 and 20 (StarDayGiftDue)
    /// A star day (a chapter's days 19 and 20) gives one star the first time it is opened on the map (owner, 27 December
    /// 2026: "we give one star on each of these two days when these days are clicked on for the first time").
    public bool StarDayGiftDue(int dayIndex) => currentSession != null && Chapter.IsStarDay(dayIndex) && (currentSession.starDayGifts == null || !currentSession.starDayGifts.Contains(dayIndex));
    public void GiveStarDayStar(int dayIndex)
    {
        if (!StarDayGiftDue(dayIndex)) return;
        if (currentSession.starDayGifts == null) currentSession.starDayGifts = new List<int>();
        currentSession.starDayGifts.Add(dayIndex); currentSession.starsGranted += 1; SaveSession();
    }
    public void GiveChapter2Star()
    {
        if (currentSession == null || currentSession.chapter2StarGiven) return;
        currentSession.chapter2StarGiven = true; currentSession.starsGranted += 1; SaveSession();
    }
    public void GiveDay9Star()
    {
        if (currentSession == null || currentSession.day9StarGiven) return;
        currentSession.day9StarGiven = true; currentSession.starsGranted += 1; SaveSession();
    }
    /// Never since 18 December 2026: chapter 2 no longer opens by a scene after a day; it opens on the game map with
    /// stars (UnlockChapter2WithStars). The older rule: chapter 2 not claimed and the main days done.
    public bool Chapter2CeremonyDue => false;
    /// The star is the player's and chapter 2 is open (saved at once, so leaving mid-scene loses nothing).
    public void ClaimChapter2()
    {
        if (currentSession == null || currentSession.chapter2Claimed) return;
        if (!currentSession.day9StarGiven) currentSession.starsGranted += 1;   // the star once, whichever came first
        currentSession.day9StarGiven = true; currentSession.chapter2Claimed = true; SaveSession();
    }
    /// The star shop's chef (owner, 20 November 2026: "Add another star item - chef, he is locked, costs 20 stars, lock him
    /// for now, we won't unlock for now until later release").
    public const string StarChefName = "StarChef"; public const int StarChefPrice = 20;
    /// A dining table set for the star shop (owner, 20 November 2026: "Add one more locked item in star shop, the icon
    /// looks like a dining table set"), locked like the chef.
    public const string StarTableName = "StarTable"; public const int StarTablePrice = 20;   // 20 since 27 December 2026 (chapters of 20 days);   // 12 stars since 23 December 2026 (owner: "i want this to be unlockable around 5 levels in chapter 3": five days of chapter 3 give 10 to 15 stars; it was 25)
    /// Locked cards still show in the shop, with a padlock, and take no taps (owner, 20 November 2026): a food until its
    /// chapter opens; the yoga lady's star card until she has been bought as a customer; the chef for now.
    public static bool IsLockedInShop(string foodType)
    {
        if (foodType == null) return false;
        if (foodType == StarChefName) return true;
        if (foodType == StarTableName) return !IsChapterOpen(3);   // the cabin's second table, from chapter 3's opening (owner, 23 December 2026)
        if (foodType == YogaHire.ItemName) { var s = Instance != null ? Instance.GetCurrentSession() : null; return s == null || s.purchasedCharacters == null || !s.purchasedCharacters.Contains("Yoga"); }
        return UnlockChapter.TryGetValue(foodType, out var c) && !IsChapterOpen(c);
    }
    /// What a locked card says when something tries to buy it anyway.
    public static string LockReason(string key) =>
        key == StarChefName ? "Coming soon" : key == StarTableName ? "Opens with chapter 3" : key == YogaHire.ItemName ? "Hire her as a customer first" : "Opens with chapter 2";

    #region RECIPES BY DAY (owner, 18 December 2026)

    /// Recipes are not bought any more: each comes with a day of its chapter, on a "New recipe!" card when that day
    /// starts (owner, 18 December 2026: "let's unlock item in the beginning of a day, show a new recipe card ... at day
    /// 2, unlock juice, at day 4 unlock choux, at day 7 unlock cake ... chapter 2, at day 1, ice cream, at day 3
    /// coconut, at day 5 cookies"). Bread, Coffee and Apple are there from the start. The ice cream needs no purchase
    /// (chapter 2's fixed food); it is listed for its card.
    public static readonly (int chapter, int day, string food)[] RecipeDays =
    {
        // spread over ten main days since 21 December 2026 (were days 2, 4, 7 and 1, 3, 5)
        (1, 2, "Juice"), (1, 5, "Choux"), (1, 8, "Cake"),
        (2, 1, "IceCream"), (2, 3, "Coconut"), (2, 6, "Cookies"),
    };
    /// Upgrades that come with a day like the recipes, on the same card (owner, 21 December 2026: "in chapter two I want
    /// the bigger ice cream station to be unlocked on a certain day. You can pick one for me"): chocolate and mint on
    /// chapter 2's day 7, as the cake comes on chapter 1's day 7, so chapter 2 brings something on days 1, 3, 5 and 7.
    /// The card's name is the old shop card's (gone: ShopManager.RemovedCards); a player who bought it keeps it.
    public static readonly (int chapter, int day, string card, string food, int level)[] UpgradeDays =
    {
        (2, 8, "IceCreamUpgrade", "IceCream", 2),   // day 8 of ten main days since 21 December 2026, as the cake is chapter 1's
    };
    /// True when today's day brings this upgrade (it is given at the day's start, after the table's things are built,
    /// so they ask this as well: the big ice cream station has its four wells on the day itself, 21 December 2026)
    public bool UpgradeComesToday(string card)
    {
        var at = GetCurrentLevelIndex();
        foreach (var u in UpgradeDays) if (u.card == card && Chapter.Of(at) == u.chapter && Chapter.DayInChapter(at) >= u.day) return true;
        return false;
    }
    private bool UpgradeHeld(string card)
    {
        foreach (var u in UpgradeDays) if (u.card == card) return GetFoodUpgradeLevel(u.food) >= u.level;
        return false;
    }

    /// Customers who come with a day, on a "New customer!" card like a recipe's (owner, 24 December 2026: "let's only
    /// keep yoga lady and chef as new customer in shop ... for all customers, unlock them along the way, use a new
    /// customer cards, just like new recipe ... spread them out in chapter 1, espiecally the days we don;'t have new
    /// recipe shown , we can unlock customers"). Grandma and the Businessman left the shop (ShopManager.RemovedCards);
    /// the Girl, the Boy and the Kid are there from the start (the owner's day 1 line, CustomerManager.Day1Line).
    /// Every slot reached brings the next one of CustomersByDay the player does not have: chapter 1's days 4 and 7 (the
    /// recipes come on days 2, 5 and 8), and chapter 2's days 2 and 4 for a player who went to the beach before those.
    /// Chapter 3 seats everybody anyway. Whoever bought one of them before keeps them.
    public static readonly string[] CustomersByDay = { "Grandma", "Businessman" };
    public static readonly (int chapter, int day)[] CustomerDays = { (1, 4), (1, 7), (2, 2), (2, 4) };
    public static bool IsCustomerByDay(string who) => System.Array.IndexOf(CustomersByDay, who) >= 0;
    private bool HasCustomer(string who) => currentSession != null && currentSession.purchasedCharacters != null && currentSession.purchasedCharacters.Contains(who);

    /// The customers who arrive when this day starts (RecipeCard.Prepare gives them and shows their cards).
    public List<string> CustomersDueAt(int dayIndex)
    {
        var due = new List<string>(); if (currentSession == null) return due;
        var ch = Chapter.Of(dayIndex); var day = Chapter.DayInChapter(dayIndex); if (ch >= 3) return due;
        var reached = 0;
        foreach (var s in CustomerDays) if ((s.chapter == ch && s.day <= day) || DaysDoneIn(s.chapter) >= s.day) reached++;
        var have = 0; foreach (var who in CustomersByDay) if (HasCustomer(who)) have++;
        foreach (var who in CustomersByDay)
        {
            if (have >= reached) break;
            if (!HasCustomer(who)) { due.Add(who); have++; }
        }
        return due;
    }

    /// True for a food that comes with a day (its shop card is gone: ShopManager.RemovedCards).
    public static bool IsRecipeByDay(string food) { foreach (var r in RecipeDays) if (r.food == food) return true; return false; }

    private bool RecipeHeld(string food) =>
        currentSession != null && ((currentSession.purchasedFoodItems != null && currentSession.purchasedFoodItems.Contains(food))
                                   || (currentSession.recipeCardsSeen != null && currentSession.recipeCardsSeen.Contains(food)));

    /// The recipes that arrive when this day starts: every recipe of the day's chapter whose day has come and that the
    /// player does not have yet (so a save from before gets the ones it never bought, on its next day there).
    public List<string> RecipesDueAt(int dayIndex)
    {
        var due = new List<string>(); if (currentSession == null) return due;
        var ch = Chapter.Of(dayIndex); var day = Chapter.DayInChapter(dayIndex);
        foreach (var r in RecipeDays) if (r.chapter == ch && r.day <= day && !RecipeHeld(r.food)) due.Add(r.food);
        foreach (var u in UpgradeDays) if (u.chapter == ch && u.day <= day && !UpgradeHeld(u.card)) due.Add(u.card);
        return due;
    }

    /// The cards a day still owes: lined up when the day was opened, taken off once the card and the kitchen's demo have run
    /// (RecipeCard). The recipe itself is given before its card, so closing the app under the card lost both for good.
    public List<string> CardsWaitingAt(int dayIndex)
    {
        var list = new List<string>(); if (currentSession == null || currentSession.cardsWaiting == null) return list;
        var key = dayIndex + "|"; foreach (var c in currentSession.cardsWaiting) if (c.StartsWith(key)) list.Add(c.Substring(key.Length));
        return list;
    }
    public void SetCardsWaiting(int dayIndex, List<string> cards)
    {
        if (currentSession == null) return;
        if (currentSession.cardsWaiting == null) currentSession.cardsWaiting = new List<string>();
        var key = dayIndex + "|"; var had = currentSession.cardsWaiting.RemoveAll(c => c.StartsWith(key));
        if (cards != null) foreach (var c in cards) currentSession.cardsWaiting.Add(key + c);
        if (had > 0 || (cards != null && cards.Count > 0)) SaveSession();
    }

    /// Gives a recipe: bought (unless it is a chapter's fixed food), marked as carded, new in the next arrangement.
    public void GrantRecipe(string food, bool markNew = true)
    {
        if (currentSession == null || string.IsNullOrEmpty(food)) return;
        foreach (var u in UpgradeDays)
            if (u.card == food)
            {
                if (currentSession.foodUpgradeLevels == null) currentSession.foodUpgradeLevels = new Dictionary<string, int>();
                currentSession.foodUpgradeLevels[u.food] = Mathf.Max(GetFoodUpgradeLevel(u.food), u.level);
                SaveSession(); return;
            }
        if (currentSession.recipeCardsSeen == null) currentSession.recipeCardsSeen = new List<string>();
        if (!currentSession.recipeCardsSeen.Contains(food)) currentSession.recipeCardsSeen.Add(food);
        if (currentSession.purchasedFoodItems == null) currentSession.purchasedFoodItems = new List<string>();
        var fixedFood = false; foreach (var kv in FixedFood) if (kv.Value == food) fixedFood = true;
        if (!fixedFood && !currentSession.purchasedFoodItems.Contains(food))
        {
            currentSession.purchasedFoodItems.Add(food);
            OnFoodItemPurchased?.Invoke(food);
        }
        if (markNew) NoteNew("Food:" + food); else SaveSession();
    }

    /// A recipe whose day is already finished is the player's, card or not (a save from before 18 December 2026 that
    /// is past the day; also any save the card missed). Silent: no card, the food just wears NEW in the arrangement.
    private void GrantPassedRecipes()
    {
        if (currentSession == null) return;
        foreach (var r in RecipeDays)
            if (DaysDoneIn(r.chapter) >= r.day && !RecipeHeld(r.food)) GrantRecipe(r.food, r.food != "IceCream");
        foreach (var u in UpgradeDays)
            if (DaysDoneIn(u.chapter) >= u.day && !UpgradeHeld(u.card)) GrantRecipe(u.card);
    }

    /// Once, for a save from before 18 December 2026: its day indexes count chapters of 12 and 16 days; they become
    /// 10 and 10. A chapter's main days went from 9 (13 in chapter 2) to 7, so whoever had finished the old main days
    /// has finished the new ones, and the three bonus days map one to one. Coins, purchases and stars are kept: the
    /// stars of days that no longer exist become spendable gift stars.
    private static int NewDone(int chapter, int oldDone)
    {
        var oldMain = Chapter.OldDaysPerChapter[chapter - 1] - Chapter.MidBonus; var main = Chapter.MidMain;
        return oldDone <= main ? oldDone : oldDone <= oldMain ? main : main + (oldDone - oldMain);
    }
    /// The old day index a new day index took its place from (-1: none).
    private static int OldDayOf(int newDay)
    {
        var ch = newDay / Chapter.MidDays + 1; var inCh = newDay % Chapter.MidDays;   // 0-based, in the ten-day chapters
        var oldFirst = 0; for (var c = 1; c < ch; c++) oldFirst += Chapter.OldDaysPerChapter[c - 1];
        var main = Chapter.MidMain; var oldMain = Chapter.OldDaysPerChapter[ch - 1] - Chapter.MidBonus;
        return oldFirst + (inCh < main ? inCh : oldMain + (inCh - main));
    }
    /// Tips and a day's pay (20 December 2026): in a save from before, every finished day counts as paid for its best
    /// stars, so replaying an old day pays only a better result's gain (never the whole new day's pay on top of the
    /// old money). The coins themselves stay as they are.
    private void MigrateToDayPay()
    {
        var s = currentSession; if (s == null || s.payVersion >= 1) return;
        s.payVersion = 1;
        if (s.levelStars == null) return;
        if (s.starBonusPaid == null) s.starBonusPaid = new List<int>();
        while (s.starBonusPaid.Count < s.levelStars.Count) s.starBonusPaid.Add(0);
        for (var i = 0; i < s.levelStars.Count; i++) s.starBonusPaid[i] = Mathf.Max(s.starBonusPaid[i], LevelManager.StarBonus(s.levelStars[i]));
    }
    /// Once, for a save from before a chapter always had to be paid for (27 December 2026): a chapter that was open because
    /// the one before it is finished stays open.
    private void KeepOpenChapters()
    {
        var s = currentSession; if (s == null || s.openVersion >= 1) return;
        s.openVersion = 1;
        if (DaysDoneIn(1) >= Chapter.DaysIn(1)) s.chapter2Claimed = true;
        if (DaysDoneIn(2) >= Chapter.DaysIn(2)) s.chapter3Claimed = true;
    }
    /// Once, for a save from before the ice cream glasses were sold (27 December 2026): a game that has chapter 2 open
    /// keeps every glass it had, all six. A game that has not seen the station yet starts with three like a new one.
    private void KeepIceCreamCups()
    {
        var s = currentSession; if (s == null || s.cupsVersion >= 1) return;
        s.cupsVersion = 1;
        if (!(s.chapter2Claimed || DaysDoneIn(2) > 0)) return;
        if (s.foodUpgradeLevels == null) s.foodUpgradeLevels = new Dictionary<string, int>();
        s.foodUpgradeLevels[IceCreamStation.CupUpgrade] = MaxUpgradeLevel(IceCreamStation.CupUpgrade);
    }
    /// Once, for a save of the chapters of 12, 12 and 15 days (21 to 27 December 2026; the store game 2026.12.23 to
    /// 2026.12.25, and any older save after its own steps): every chapter becomes 20 days. A day keeps its place in its
    /// chapter (day 8 stays day 8), so the days done, their stars and their paid pay move with their index: chapter 2's
    /// first day from index 12 to 20, chapter 3's from 24 to 40. The new days of each chapter come after the old ones,
    /// and a chapter that was finished has days to play again. An open chapter stays open (chapter2Claimed,
    /// chapter3Claimed, or a day played in it). The gift stars already given stay; the star days give theirs.
    private void MigrateToTwentyDays()
    {
        var s = currentSession; if (s == null || s.daysVersion >= 2) return;
        s.daysVersion = 2;
        var old = Chapter.TwelveDays;
        int OldFirst(int c) { var f = 0; for (var i = 1; i < c; i++) f += old[i - 1]; return f; }
        int OldChapter(int i) { var c = 1; while (c < old.Length && i >= OldFirst(c + 1)) c++; return c; }
        int Moved(int i) { if (i < 0) return i; var c = OldChapter(i); return Chapter.FirstDay(c) + Mathf.Min(i - OldFirst(c), old[c - 1] - 1); }
        int Own(int i) => s.chapterDone != null && i < s.chapterDone.Count ? s.chapterDone[i] : 0;
        var done = new List<int>();
        for (var c = 1; c <= old.Length; c++) done.Add(Mathf.Clamp(Mathf.Max(Own(c - 1), s.levelsCompleted - OldFirst(c)), 0, old[c - 1]));
        // a gift star of the old chapters (chapter 1's day 10, chapter 2's day 8) that was reached but not picked up on the map yet: those days give none now
        if (done[0] >= Chapter2OpensAfterDays - 1 && !s.day9StarGiven) { s.day9StarGiven = true; s.starsGranted += 1; }
        if (done[1] >= Chapter2StarDay - 1 && !s.chapter2StarGiven) { s.chapter2StarGiven = true; s.starsGranted += 1; }
        List<int> MoveList(List<int> from) { if (from == null) return null; var n = new List<int>(); for (var i = 0; i < from.Count; i++) { var j = Moved(i); while (n.Count <= j) n.Add(0); n[j] = Mathf.Max(n[j], from[i]); } return n; }
        s.levelStars = MoveList(s.levelStars); s.starBonusPaid = MoveList(s.starBonusPaid);
        if (s.starBonusPaidDays != null) for (var i = 0; i < s.starBonusPaidDays.Count; i++) s.starBonusPaidDays[i] = Moved(s.starBonusPaidDays[i]);
        // the journal's pages keep the day they were earned on: "id|day", the day counted from 1 over all chapters
        if (s.journal != null) for (var i = 0; i < s.journal.Count; i++)
        {
            var bits = s.journal[i] != null ? s.journal[i].Split('|') : null;
            if (bits != null && bits.Length == 2 && int.TryParse(bits[1], out var day) && day > 0) s.journal[i] = bits[0] + "|" + (Moved(day - 1) + 1);
        }
        s.chapterDone = done;
        s.levelsCompleted = done[0];   // chapter 1 has days left again: the unbroken run is chapter 1's days
        var oldCurrent = s.currentLevel; var oc = OldChapter(Mathf.Max(0, oldCurrent));
        s.currentLevel = Chapter.FirstDay(oc) + Mathf.Min(done[oc - 1], Chapter.DaysIn(oc) - 1);   // that chapter's next day
        s.bonusShown = null;   // the star days are new: the map shows them when they are reached
        Debug.Log($"Save moved to chapters of 20 days: done {done[0]}, {done[1]}, {done[2]}; next day index {oldCurrent} -> {s.currentLevel}");
    }
    /// Once, for a save of the ten-day chapters (18 to 21 December 2026): each chapter becomes twelve days (10 main + 2
    /// bonus). A chapter's days keep their places (day 8 stays day 8), so the days done, their stars and their paid
    /// bonus move with their index from 10 a chapter to 12 a chapter; the two new days of each chapter come after.
    private void MigrateToTwelveDays()
    {
        var s = currentSession; if (s == null || s.daysVersion >= 1) return;
        s.daysVersion = 1;
        int Moved(int mid) => mid < 0 ? mid : Chapter.FirstDay(mid / Chapter.MidDays + 1) + mid % Chapter.MidDays;
        int Own(int i) => s.chapterDone != null && i < s.chapterDone.Count ? s.chapterDone[i] : 0;
        var run = s.levelsCompleted;
        var done = new List<int>();
        for (var c = 0; c < 3; c++) done.Add(Mathf.Clamp(Mathf.Max(Own(c), run - c * Chapter.MidDays), 0, Chapter.MidDays));
        List<int> MoveList(List<int> old) { if (old == null) return null; var n = new List<int>(); for (var i = 0; i < old.Count; i++) { var j = Moved(i); while (n.Count <= j) n.Add(0); n[j] = old[i]; } return n; }
        s.levelStars = MoveList(s.levelStars); s.starBonusPaid = MoveList(s.starBonusPaid);
        if (s.starBonusPaidDays != null) for (var i = 0; i < s.starBonusPaidDays.Count; i++) s.starBonusPaidDays[i] = Moved(s.starBonusPaidDays[i]);
        if (done[0] >= Chapter.MidDays && !s.chapter2Claimed) s.chapter2Claimed = true;   // chapter 1 was finished: chapter 2 stays open
        s.chapterDone = done;
        s.levelsCompleted = done[0];   // no chapter is complete any more: the run is chapter 1's days
        var oldCurrent = s.currentLevel; var oc = Mathf.Clamp(oldCurrent / Chapter.MidDays + 1, 1, 3);
        s.currentLevel = Chapter.FirstDay(oc) + Mathf.Min(done[oc - 1], Chapter.DaysIn(oc) - 1);
        s.bonusShown = null;   // the bonus days moved: the map shows them again when they are reached
        Debug.Log($"Save moved to chapters of 12 days: done {done[0]}, {done[1]}, {done[2]}; next day index {oldCurrent} -> {s.currentLevel}");
    }

    /// Once, for a save of the store game (chapters of 12 and 16 days, before 18 December 2026), straight to the chapters
    /// of 12 days. Chapter.LevelSlot is the same day for the same index, so chapter 1's days keep their places and chapter
    /// 2 keeps its first 12; only chapter 2's old days 13 to 16 are gone (their stars stay spendable). Going through the
    /// ten-day chapters instead (MigrateToRecipeFlow then MigrateToTwelveDays) dropped days 8 and 9 and moved stars.
    private void MigrateLiveToTwelveDays()
    {
        var s = currentSession; if (s == null || s.flowVersion >= 1 || s.daysVersion >= 1) return;
        s.flowVersion = 1; s.daysVersion = 1;
        const int old1 = 12, old2 = 16; var days1 = Chapter.DaysIn(1); var days2 = Chapter.DaysIn(2); var keep = days1 + days2;
        int Own(int i) => s.chapterDone != null && i < s.chapterDone.Count ? s.chapterDone[i] : 0;
        var d1 = Mathf.Clamp(Mathf.Max(s.levelsCompleted, Own(0)), 0, old1);
        var d2 = Mathf.Clamp(Mathf.Max(s.levelsCompleted - old1, Own(1)), 0, old2);
        var wasInChapter2 = s.currentLevel >= old1;
        int n1 = Mathf.Min(d1, days1), n2 = Mathf.Min(d2, days2);
        // stars and the paid star bonus keep their indexes; those of the days that are gone stay spendable
        var had = 0; var kept = 0;
        if (s.levelStars != null) { for (var i = 0; i < s.levelStars.Count; i++) { had += s.levelStars[i]; if (i < keep) kept += s.levelStars[i]; } if (s.levelStars.Count > keep) s.levelStars.RemoveRange(keep, s.levelStars.Count - keep); }
        if (s.starBonusPaid != null && s.starBonusPaid.Count > keep) s.starBonusPaid.RemoveRange(keep, s.starBonusPaid.Count - keep);
        if (s.starBonusPaidDays != null) s.starBonusPaidDays.RemoveAll(d => d >= keep);
        s.starsGranted += Mathf.Max(0, had - kept);
        s.chapterDone = new List<int> { n1, n2 };
        s.levelsCompleted = n1 + (n1 >= days1 ? n2 : 0);
        s.currentLevel = wasInChapter2 ? days1 + Mathf.Min(n2, days2 - 1) : Mathf.Min(n1, days1 - 1);
        s.bonusShown = null;
        // as in MigrateToRecipeFlow: the ovens, chapter 2 for whoever had opened it under the old rule, the ice cream card
        if (s.foodUpgradeLevels != null && !s.foodUpgradeLevels.ContainsKey("Oven"))
        {
            var ovens = 0; foreach (var f in s.purchasedFoodItems ?? new List<string>()) if (StationOf(f) == "Oven") ovens++;
            s.foodUpgradeLevels["Oven"] = Mathf.Clamp(ovens, 1, 3);
        }
        if (d1 >= old1 - Chapter.MidBonus && !s.chapter2Claimed) { s.chapter2Claimed = true; if (!s.day9StarGiven) { s.day9StarGiven = true; s.starsGranted += 1; } }
        else if (s.chapter2Claimed) s.day9StarGiven = true;
        if (d2 > 0) { if (s.recipeCardsSeen == null) s.recipeCardsSeen = new List<string>(); if (!s.recipeCardsSeen.Contains("IceCream")) s.recipeCardsSeen.Add("IceCream"); }
        Debug.Log($"Store save moved to chapters of 12 days: chapter 1 {d1} -> {n1}, chapter 2 {d2} -> {n2}, next day index {s.currentLevel}, stars {had} ({kept} on days)");
    }

    private void MigrateToRecipeFlow()
    {
        var s = currentSession; if (s == null || s.flowVersion >= 1) return;
        s.flowVersion = 1;
        const int old1 = 12, old2 = 16;
        int Own(int i) => s.chapterDone != null && i < s.chapterDone.Count ? s.chapterDone[i] : 0;
        var d1 = Mathf.Clamp(Mathf.Max(s.levelsCompleted, Own(0)), 0, old1);
        var d2 = Mathf.Clamp(Mathf.Max(s.levelsCompleted - old1, Own(1)), 0, old2);
        var wasInChapter2 = s.currentLevel >= old1;
        int n1 = NewDone(1, d1), n2 = NewDone(2, d2);

        // stars and the star bonus paid, day by day
        var oldStars = s.levelStars ?? new List<int>(); var oldPaid = s.starBonusPaid ?? new List<int>(); var oldPaidDays = s.starBonusPaidDays ?? new List<int>();
        var total = 2 * Chapter.MidDays;
        var stars = new List<int>(); var paid = new List<int>(); var paidDays = new List<int>(); var kept = 0; var had = 0;
        foreach (var v in oldStars) had += v;
        for (var d = 0; d < total; d++)
        {
            var o = OldDayOf(d);
            var st = o >= 0 && o < oldStars.Count ? oldStars[o] : 0; stars.Add(st); kept += st;
            paid.Add(o >= 0 && o < oldPaid.Count ? oldPaid[o] : 0);
            if (oldPaidDays.Contains(o)) paidDays.Add(d);
        }
        while (stars.Count > 0 && stars[stars.Count - 1] == 0 && paid[paid.Count - 1] == 0) { stars.RemoveAt(stars.Count - 1); paid.RemoveAt(paid.Count - 1); }
        s.levelStars = stars; s.starBonusPaid = paid; s.starBonusPaidDays = paidDays;
        s.starsGranted += Mathf.Max(0, had - kept);   // the stars of the days that are gone stay spendable

        s.chapterDone = new List<int> { n1, n2 };
        s.levelsCompleted = n1 + (n1 >= Chapter.MidDays ? n2 : 0);
        s.currentLevel = wasInChapter2 ? Chapter.MidDays + Mathf.Min(n2, Chapter.MidDays - 1) : Mathf.Min(n1, Chapter.MidDays - 1);

        // the ovens a save has are settled before any recipe is given (a save with no "Oven" level counts its oven foods)
        if (s.foodUpgradeLevels != null && !s.foodUpgradeLevels.ContainsKey("Oven"))
        {
            var ovens = 0; foreach (var f in s.purchasedFoodItems ?? new List<string>()) if (StationOf(f) == "Oven") ovens++;
            s.foodUpgradeLevels["Oven"] = Mathf.Clamp(ovens, 1, 3);
        }
        // whoever had finished the old main days had earned chapter 2 under the old rule (its opening scene on the map,
        // with a star): it is open for them, star included, without paying stars on the game map
        if (d1 >= old1 - Chapter.MidBonus && !s.chapter2Claimed) { s.chapter2Claimed = true; if (!s.day9StarGiven) { s.day9StarGiven = true; s.starsGranted += 1; } }
        else if (s.chapter2Claimed) s.day9StarGiven = true;   // chapter 2 was opened before the gift star existed: no gift now (as before)
        // the ice cream's card is not for a player who has already sold some
        if (d2 > 0) { if (s.recipeCardsSeen == null) s.recipeCardsSeen = new List<string>(); if (!s.recipeCardsSeen.Contains("IceCream")) s.recipeCardsSeen.Add("IceCream"); }
        Debug.Log($"Save moved to chapters of 10 days: chapter 1 {d1} -> {n1} days done, chapter 2 {d2} -> {n2}, next day index {s.currentLevel}, stars {had} ({kept} on days)");
    }

    #endregion

    /// Chapter of the day being played (always 1 while Chapter.Count is 1).
    public static int CurrentChapter =>
        Mathf.Clamp(Chapter.Of(Instance != null ? Instance.GetCurrentLevelIndex() : 0), 1, Chapter.Count);

    #region MENU BOOK (owner, 14 October 2026)

    /// Each food's station in the kitchen, and how many foods a station can have switched on at once.
    public static readonly Dictionary<string, string> FoodStation = new Dictionary<string, string>
    {
        { "Bread", "Oven" }, { "Cake", "Oven" }, { "Choux", "Oven" }, { "Cookies", "Oven" },
        { "Coffee", "Machine" }, { "Juice", "Counter" }, { "Apple", "Counter" }, { "Coconut", "Counter" }, { "IceCream", "Machine" }
    };
    // No Oven cap since 25 October 2026 (owner: any oven bakes any recipe, so every baked food can be on the menu at once)
    // No cap at all since 15 November 2026 (owner: "do we have cap on how many items to put on menu? we should allow as
    // much as possible, no cap"). The old numbers (Machine 1, Counter 2, nine on the paper) could not be reached by the
    // foods the game has, at most seven in a chapter, but a new food would have met them. The paper holds thirty.
    public static readonly Dictionary<string, int> StationCap = new Dictionary<string, int> { { "Oven", 99 }, { "Machine", 99 }, { "Counter", 99 } };
    public const int MinEnabledFoods = 2;
    public const int MaxEnabledFoods = 99;
    public static string StationOf(string foodType) => foodType != null && FoodStation.TryGetValue(foodType, out var st) ? st : "Other";
    public static int CapOf(string station) => StationCap.TryGetValue(station, out var cap) ? cap : 99;

    private List<string> EnabledList()
    {
        if (currentSession == null) return null;
        if (currentSession.enabledFoodItems == null)
            currentSession.enabledFoodItems = new List<string>(currentSession.purchasedFoodItems ?? new List<string>());
        return currentSession.enabledFoodItems;
    }

    /// Switched on in the menu book (bought or not). No session: everything is on.
    /// Since 18 December 2026 always true: the menu is not chosen any more (owner: "we shouldn't need the function of
    /// customize menu, since oven item will never exceeds three, let's remove that function"); every food the player
    /// has is in play on its chapter's days. The save's enabledFoodItems list is kept but no longer read here.
    public bool IsFoodItemEnabled(string foodType) => true;

    /// The one rule: a food is in play (table, kitchen, orders) when it is bought and switched on.
    public bool IsFoodItemActive(string foodType) => Chapter3Proto.DayOn && !string.IsNullOrEmpty(foodType) ? foodType == "Cookies"   // a chapter 3 day: the cookies are the menu (the kitchen shows nothing of the truck's foods, the ovens bake cookies)
        : IsFoodItemPurchased(foodType) && IsFoodItemEnabled(foodType) && IsFoodInSeason(foodType) && !ComesLater(foodType);

    /// A day played again keeps its own menu: only the recipes that had come by that day (owner, 28 December 2026, "a
    /// replayed day: with the newer recipes or not?", ticked "Yes, build it"), so chapter 1 has no chapter 2 cookies either.
    /// Its star line was set for that menu. Upgrades, customers and decorations stay. Only on a day already done: a new day has every recipe the player
    /// holds, so a save that bought its recipes early (before 18 December 2026) loses nothing on the way.
    public bool ComesLater(string foodType)
    {
        if (currentSession == null || string.IsNullOrEmpty(foodType)) return false;
        var at = GetCurrentLevelIndex(); if (!IsDayDone(at)) return false;
        var chapter = Chapter.Of(at);
        foreach (var r in RecipeDays) if (r.food == foodType) return r.chapter > chapter || (r.chapter == chapter && r.day > Chapter.DayInChapter(at));
        return false;
    }
    /// Today leaves out a recipe of its own chapter that the player holds. The kept table and kitchen are then not written over (UpdateFoodPositions,
    /// KitchenArrange.Commit): they hold the places of the foods that are away, and what is moved into their gaps today
    /// would stand on them tomorrow. (A later chapter's recipe is away on every done day here: it needs no place kept.)
    public bool MenuIsShorter
    {
        get { foreach (var r in RecipeDays) if (r.chapter == CurrentChapter && ComesLater(r.food) && RecipeHeld(r.food)) return true; return false; }
    }

    /// Foods switched on at this station now (bought ones only).
    public int EnabledCountAtStation(string station)
    {
        var list = EnabledList(); if (list == null) return 0;
        var n = 0; foreach (var f in list) if (StationOf(f) == station && IsFoodItemPurchased(f) && IsFoodInSeason(f)) n++;
        return n;
    }

    /// Can this food be switched on now? reason = "" when yes, else why not (the station is full).
    public bool CanEnableFood(string foodType, out string reason)
    {
        reason = "";
        if (!IsFoodItemPurchased(foodType)) { reason = "not bought"; return false; }
        if (!IsFoodInSeason(foodType)) { reason = "not this chapter"; return false; }
        if (IsFoodItemEnabled(foodType)) return true;
        var st = StationOf(foodType);
        if (EnabledCountAtStation(st) >= CapOf(st)) { reason = $"{st} full"; return false; }
        var on = 0; foreach (var f in EnabledList() ?? new List<string>()) if (IsFoodItemPurchased(f) && IsFoodInSeason(f)) on++;
        if (on >= MaxEnabledFoods) { reason = "menu full"; return false; }
        return true;
    }

    /// Can this food be switched off now? At least MinEnabledFoods bought foods must stay on.
    /// A chapter's fixed food (owner, 16 October): always on the menu, cannot be taken off. Chapter 1 the coffee,
    /// chapter 2 the ice cream (once it exists).
    public static readonly Dictionary<int, string> FixedFood = new Dictionary<int, string> { { 1, "Coffee" }, { 2, "IceCream" } };
    public static bool IsFixedFood(string foodType) => foodType != null && FixedFood.TryGetValue(CurrentChapter, out var f) && f == foodType;

    public bool CanDisableFood(string foodType, out string reason)
    {
        reason = "";
        if (IsFixedFood(foodType)) { reason = "always on the menu this chapter"; return false; }
        if (!IsFoodItemEnabled(foodType)) return true;
        var list = EnabledList() ?? new List<string>();
        var on = 0; foreach (var f in list) if (IsFoodItemPurchased(f) && IsFoodInSeason(f)) on++;
        // The chapter's fixed food counts as one of the foods on: Coffee sits in the enabled list in chapter 1, the
        // ice cream never does in chapter 2 (no purchase), so without this chapter 2 asked for one food more (owner, 21 October).
        if (FixedFood.TryGetValue(CurrentChapter, out var fixedFood) && !list.Contains(fixedFood) && IsFoodItemActive(fixedFood)) on++;
        if (on <= MinEnabledFoods) { reason = $"keep at least {MinEnabledFoods} on"; return false; }
        return true;
    }

    /// Switch a bought food on or off. Returns false (and changes nothing) when the rules say no.
    public bool SetFoodEnabled(string foodType, bool on)
    {
        var list = EnabledList(); if (list == null || string.IsNullOrEmpty(foodType)) return false;
        string why;
        if (on) { if (!CanEnableFood(foodType, out why)) { Debug.Log($"Menu book: cannot switch on {foodType}: {why}"); return false; } if (!list.Contains(foodType)) list.Add(foodType); }
        else { if (!CanDisableFood(foodType, out why)) { Debug.Log($"Menu book: cannot switch off {foodType}: {why}"); return false; } list.Remove(foodType); }
        SaveSession();
        return true;
    }

    /// A sticker's spot on the menu paper, if the player has moved it.
    public bool TryGetMenuStickerSpot(string foodType, out Vector2 spot)
    {
        spot = Vector2.zero;
        var list = currentSession != null ? currentSession.menuStickerPositions : null;
        if (list == null) return false;
        foreach (var p in list) if (p.foodType == foodType) { spot = new Vector2(p.x, p.y); return true; }
        return false;
    }

    public void SetMenuStickerSpot(string foodType, Vector2 spot)
    {
        if (currentSession == null) return;
        if (currentSession.menuStickerPositions == null) currentSession.menuStickerPositions = new List<SessionData.FoodItemPosition>();
        var list = currentSession.menuStickerPositions;
        var p = list.Find(e => e.foodType == foodType);
        if (p == null) { p = new SessionData.FoodItemPosition(foodType, Vector3.zero); list.Add(p); }
        p.x = spot.x; p.y = spot.y;
        SaveSession();
    }

    #endregion

    public bool IsFoodItemPurchased(string foodType)
    {
        if (string.IsNullOrEmpty(foodType)) return true;
        if (IsHeldBack(foodType)) return false;
        if (IsFixedFood(foodType)) return true;                 // the chapter's fixed food needs no purchase (ice cream in chapter 2; 17 October)
        if (currentSession == null || currentSession.purchasedFoodItems == null) return true;
        return currentSession.purchasedFoodItems.Contains(foodType);
    }

    /// Every chapter keeps its own table (25 December 2026). There was one list, cleared and written each morning with that
    /// day's foods: a chapter 2 day forgot where the coffee stood, a chapter 1 day where the ice cream stood, and the
    /// foods of both came along at the other chapter's places. Called before the day's places are read.
    public void TakeTableOf(int chapter)
    {
        var s = currentSession; if (s == null || s.foodPlacesChapter == chapter) return;
        if (s.savedFoodPositions == null) s.savedFoodPositions = new List<SessionData.FoodItemPosition>();
        if (s.otherTables == null) s.otherTables = new List<SessionData.FoodItemPosition>();
        var from = s.foodPlacesChapter;
        if (from == 0)   // an older save: its foods say whose table it is
            from = s.savedFoodPositions.Exists(p => p.foodType == "IceCream") ? 2 : s.savedFoodPositions.Count > 0 ? 1 : chapter;
        s.foodPlacesChapter = chapter; if (from == chapter) return;
        s.otherTables.RemoveAll(p => p.chapter == from);
        foreach (var p in s.savedFoodPositions) { p.chapter = from; s.otherTables.Add(p); }
        s.savedFoodPositions = s.otherTables.FindAll(p => p.chapter == chapter);
        s.otherTables.RemoveAll(p => p.chapter == chapter);
    }

    public void UpdateFoodPositions(ServeableItem[] foodItems)
    {
        if (currentSession == null) return;
        if (MenuIsShorter) return;   // an early day played again: the kept table waits for the foods that are away today
        TakeTableOf(CurrentChapter);

        currentSession.savedFoodPositions.Clear();

        foreach (var item in foodItems)
            if (item != null && item.gameObject.activeInHierarchy)
            {
                var drag = item.GetComponent<DraggableFood>();
                var position = new SessionData.FoodItemPosition(
                    item.GetFoodType(),
                    (drag != null ? drag.RestPosition : item.transform.position) - FixedStation.Swing(item)
                );
                currentSession.savedFoodPositions.Add(position);
            }

        SaveSession(); // Persist to PlayerPrefs
        Debug.Log($"Updated session with {currentSession.savedFoodPositions.Count} food positions");
    }

    private void ApplySavedPositions(ServeableItem[] foodItems)
    {
        if (!HasSavedPositions())
        {
            Debug.Log("No saved positions to apply");
            return;
        }

        var appliedCount = 0;

        foreach (var item in foodItems)
            if (item != null && item.gameObject.activeInHierarchy)
            {
                var savedPos = currentSession.savedFoodPositions.Find(
                    p => p.foodType == item.GetFoodType()
                );

                if (savedPos != null)
                {
                    var originalZ = item.transform.position.z; // Preserve Z layer
                    item.transform.position = savedPos.ToVector3(originalZ);
                    appliedCount++;
                }
            }

        Debug.Log($"Applied {appliedCount} saved food positions (2D)");
    }

    public bool HasSavedPositions()
    {
        return currentSession != null &&
               currentSession.savedFoodPositions != null &&
               currentSession.savedFoodPositions.Count > 0;
    }


    private void InitializeSession()
    {
        // Try to load existing session
        LoadSession();

        // If no session exists or session is completed, current session will be null
        if (currentSession == null || !currentSession.isActive)
            Debug.Log("No active session found.");
        else
            Debug.Log(
                $"Loaded existing session - Total Score: {currentSession.totalScore}, Current Level: {currentSession.currentLevel + 1}");
    }

    public void StartNewSession()
    {
        var paidStars = currentSession != null ? currentSession.starsBought : 0;
        currentSession = new SessionData();
        currentSession.starsBought = paidStars;   // stars paid for with money stay through a new game: all of them can be spent again
        currentSession.kitchenDecor = new List<string>(); currentSession.kitchenDecorVersion = 1;   // a new game's kitchen is bare: its decorations are in the shop
        currentSession.flowVersion = 1; currentSession.payVersion = 1; currentSession.daysVersion = 2; currentSession.openVersion = 1; currentSession.cupsVersion = 1;
        // Daily Treats collected on the menu start the new game off
        var pending = DailyTreats.TakePending();
        if (pending > 0) currentSession.totalScore = RoundToCents(currentSession.totalScore + pending);
        currentSession.starsGranted += DailyTreats.TakePendingStars();   // the gift day's star (23 December 2026)
        GiveTestMoney();
        SaveSession();

        // Kitchen bakes and cooldowns live in static/persistent helpers; a new game starts them fresh
        KitchenTimerHelper.CancelAll();
        CooldownRegistry.ClearAll();
        CoconutInKitchen.Count = CoconutInKitchen.Full;   // the palm's coconuts are static too (21 October)
        MapScreen.ForgetTruck();                         // and the map's truck: it does not drive in from the old game's day
        MapScreen.ForgetCheers();                        // and the chapters' fanfares: they play again in the new game (24 December 2026)
        ShopFlourish.ForgetSeen();                       // and the shop's NEW labels (29 December 2026)

        Debug.Log("New session started!");

        // Notify UI of score change
        OnTotalScoreChanged?.Invoke(currentSession.totalScore);
    }

    public void ContinueSession()
    {
        if (HasActiveSession())
        {
            // Daily Treats collected on the menu
            var treats = DailyTreats.TakePending();
            if (treats > 0) { currentSession.totalScore = RoundToCents(currentSession.totalScore + treats); SaveSession(); }
            var treatStars = DailyTreats.TakePendingStars();   // the gift day's star (23 December 2026)
            if (treatStars > 0) { currentSession.starsGranted += treatStars; SaveSession(); }

            // Set the level manager to continue from the correct level (only if available)
            if (levelManager != null) levelManager.SetCurrentLevel(currentSession.currentLevel);

            // Notify UI of current total score
            OnTotalScoreChanged?.Invoke(currentSession.totalScore);
        }
        else
        {
            StartNewSession();
        }
    }

    public float GetHighScore()
    {
        return PlayerPrefs.GetFloat(HIGH_SCORE_KEY, 0f);
    }

    public bool IsNewHighScore(float currentScore)
    {
        return currentScore > GetHighScore();
    }

    public void SaveHighScore(float newHighScore)
    {
        PlayerPrefs.SetFloat(HIGH_SCORE_KEY, newHighScore);
        PlayerPrefs.Save();
        Debug.Log($"New high score saved: {newHighScore:F2}");
    }

    public bool CheckAndSaveHighScore()
    {
        var currentScore = GetTotalScore();
        var isNewRecord = IsNewHighScore(currentScore);

        if (isNewRecord) SaveHighScore(currentScore);

        return isNewRecord;
    }

    /// Adds coins to the active session. Returns false when there is no active
    /// session, so callers (e.g. the rewarded ad button) can tell the player.
    public bool AddScoreImmediately(float points)
    {
        if (currentSession == null || !currentSession.isActive) return false;

        currentSession.totalScore = RoundToCents(currentSession.totalScore + points);
        SaveSession();
        OnTotalScoreChanged?.Invoke(currentSession.totalScore);
        return true;
    }

    /// Money is a float; keep it at whole cents so "$50.00" really is 50.
    private static float RoundToCents(float value)
    {
        return Mathf.Round(value * 100f) / 100f;
    }

    public bool CanAfford(int amount)
    {
        return currentSession != null && currentSession.totalScore + 0.005f >= amount;
    }

    public (int unpurchasedFood, int unpurchasedCharacters) GetUnpurchasedItemsCount()
    {
        if (currentSession == null) return (0, 0);

        // Count purchased items
        var purchasedFoodCount = currentSession.purchasedFoodItems?.Count ?? 0;
        var purchasedCharacterCount = currentSession.purchasedCharacters?.Count ?? 0;

        // Calculate unpurchased counts
        var unpurchasedFood = Mathf.Max(0, totalFoodItems - purchasedFoodCount);
        var unpurchasedCharacters = Mathf.Max(0, totalCharacters - purchasedCharacterCount);

        return (unpurchasedFood, unpurchasedCharacters);
    }

    public void OnLevelCompleted(int levelIndex)
    {
        if (currentSession != null && currentSession.isActive)
        {
            // each chapter keeps its own count of finished days (chapter 2 opens after day 9, so they run side by side)
            var ch = Chapter.Of(levelIndex); var inChapter = levelIndex - Chapter.FirstDay(ch) + 1;
            if (currentSession.chapterDone == null) currentSession.chapterDone = new List<int>();
            while (currentSession.chapterDone.Count < ch) currentSession.chapterDone.Add(0);
            currentSession.chapterDone[ch - 1] = Mathf.Max(currentSession.chapterDone[ch - 1], inChapter);   // a replay never moves progress back
            // levelsCompleted: the unbroken run of finished days from day 1
            var run = 0;
            for (var c = 1; c <= Chapter.DaysPerChapter.Length; c++) { var d = DaysDoneIn(c); run += d; if (d < Chapter.DaysIn(c)) break; }
            currentSession.levelsCompleted = Mathf.Max(currentSession.levelsCompleted, run);
            // next: the day after; at a chapter's end, the next chapter's first unfinished day
            // (a next chapter still locked: the player stays on this chapter's last day, not in the locked chapter's shop)
            currentSession.currentLevel = Chapter.IsLastDay(levelIndex) && ch < Chapter.Count ? (IsChapterOpen(ch + 1) ? NextDayIn(ch + 1) : levelIndex) : levelIndex + 1;
            SaveSession();

            Debug.Log($"Level {levelIndex + 1} completed. Next level: {currentSession.currentLevel + 1}");
        }
    }

    /// All stars earned so far: the best of every day, summed (shown in the shop, owner 11 November 2026).
    public int GetTotalStars()
    {
        var list = currentSession?.levelStars; var n = 0;
        if (list != null) foreach (var v in list) n += v;
        return n;
    }

    /// Stars left to spend in the star shop: earned minus spent.
    /// TestFlight and development builds only: stars to open the chapters and anything else (owner, 21 December 2026: "for
    /// test flight build, gave the player a bunch of stars"); never saved, never in the store game
    public static int TestStars => Chapter.TestBuild ? 100 : 0;
    /// $ 1000 for a game played on a test build, once per game: a new game gets it at its start, a game begun before gets
    /// it when it is loaded (owner, 23 December 2026: "in the test fight version, give 1000 money. make sure all of these
    /// are only for test fight, the extra shop button etc"). Like the test stars and the map's SHOP button it hangs on
    /// Chapter.TestBuild, false in a store build and in the editor. True when it was given now.
    public const int TestMoney = 1000;
    private bool GiveTestMoney()
    {
        if (!Chapter.TestBuild || currentSession == null || currentSession.testMoneyGiven) return false;
        currentSession.testMoneyGiven = true; currentSession.totalScore = RoundToCents(currentSession.totalScore + TestMoney);
        return true;
    }
    public int StarsAvailable => Mathf.Max(0, GetTotalStars() + TestStars + (currentSession != null ? currentSession.starsBought + currentSession.starsGranted + currentSession.starsFromCoins : 0) - (currentSession != null ? currentSession.starsSpent : 0));

    /// One star for the star shop, paid in coins by the shop (which takes the coins first).
    public bool BuyStarWithCoins()
    {
        if (currentSession == null) return false;
        currentSession.starsFromCoins += 1;
        SaveSession();
        return true;
    }

    public bool TryGetHandleHeight(bool kitchen, out float worldY)
    {
        worldY = 0f; if (currentSession == null) return false;
        if (kitchen) { worldY = currentSession.handleKitchenY; return currentSession.handleKitchenSet; }
        worldY = currentSession.handleTableY; return currentSession.handleTableSet;
    }

    /// Every chapter keeps its own kitchen, as its own table (TakeTableOf; 25 December 2026). A kitchen kept before that
    /// day is every chapter's, but not chapter 2's for a player who has not been there: that one starts tidy
    /// (KitchenArrange.Beach).
    private void TakeKitchenOf(int chapter)
    {
        var s = currentSession; if (s == null || s.kitchenChapter == chapter) return;
        if (s.kitchenPlaces == null) s.kitchenPlaces = new List<SessionData.FoodItemPosition>();
        if (s.otherKitchens == null) s.otherKitchens = new List<SessionData.FoodItemPosition>();
        for (var c = 1; c <= 3; c++)
        {
            if (s.kitchenChapter == 0 ? c == 2 && !s.tutorial2Seen && DaysDoneIn(2) == 0 : c != s.kitchenChapter) continue;
            s.otherKitchens.RemoveAll(p => p.chapter == c);
            foreach (var p in s.kitchenPlaces) s.otherKitchens.Add(new SessionData.FoodItemPosition(p.foodType, new Vector3(p.x, p.y, 0f)) { chapter = c });
        }
        s.kitchenPlaces = s.otherKitchens.FindAll(p => p.chapter == chapter);
        s.otherKitchens.RemoveAll(p => p.chapter == chapter); s.kitchenChapter = chapter;
    }

    /// The kitchen pieces' places from the save (name to foot); null when none were ever kept.
    public Dictionary<string, Vector2> GetKitchenPlaces()
    {
        TakeKitchenOf(CurrentChapter);
        if (currentSession == null || currentSession.kitchenPlaces == null || currentSession.kitchenPlaces.Count == 0) return null;
        if (currentSession.kitchenLayout != KitchenArrange.LayoutVersion) return null;   // kept for older game places
        var d = new Dictionary<string, Vector2>();
        foreach (var p in currentSession.kitchenPlaces) if (p != null && !string.IsNullOrEmpty(p.foodType)) d[p.foodType] = new Vector2(p.x, p.y);
        return d;
    }

    public void SetKitchenPlaces(Dictionary<string, Vector2> places)
    {
        if (currentSession == null || places == null) return;
        TakeKitchenOf(CurrentChapter);
        currentSession.kitchenPlaces = new List<SessionData.FoodItemPosition>();
        currentSession.kitchenLayout = KitchenArrange.LayoutVersion;
        foreach (var kv in places) currentSession.kitchenPlaces.Add(new SessionData.FoodItemPosition(kv.Key, new Vector3(kv.Value.x, kv.Value.y, 0f)));
        SaveSession();
    }

    public void SetHandleHeight(bool kitchen, float worldY)
    {
        if (currentSession == null) return;
        if (kitchen) { currentSession.handleKitchenY = worldY; currentSession.handleKitchenSet = true; }
        else { currentSession.handleTableY = worldY; currentSession.handleTableSet = true; }
        SaveSession();
    }

    /// Stars paid for with money are added to what can be spent, in one save.
    public void AddBoughtStars(int stars)
    {
        if (currentSession == null || stars <= 0) return;
        currentSession.starsBought += stars;
        SaveSession();
    }

    public bool OwnsStarItem(string itemName) => currentSession != null && currentSession.starItems != null && currentSession.starItems.Contains(itemName);

    /// Buys a star shop item: takes the stars and records the item in one save. False when owned already or with too few
    /// stars.
    public bool BuyWithStars(string itemName, int stars)
    {
        if (currentSession == null || string.IsNullOrEmpty(itemName) || stars < 0 || OwnsStarItem(itemName) || StarsAvailable < stars) return false;
        if (currentSession.starItems == null) currentSession.starItems = new List<string>();
        currentSession.starsSpent += stars;
        currentSession.starItems.Add(itemName);
        SaveSession();
        return true;
    }

    /// Best stars earned on a day (0 when never played).
    public int GetLevelStars(int levelIndex)
    {
        var list = currentSession?.levelStars;
        return list != null && levelIndex >= 0 && levelIndex < list.Count ? list[levelIndex] : 0;
    }

    /// Records the stars of a finished day (keeps the best) and pays the one-time three-star bonus.
    /// Returns the bonus paid now (0 when not three stars, or already paid for that day).
    /// Records the day's stars and pays the star bonus (owner, 26 November 2026: "for day end, 1 star give 10 coins, 2 star
    /// give 30 coins, 3 star give 100 coins", then "actually 3 star give 60 coins"; LevelManager.StarBonus). A day pays up
    /// to its best: a better result later pays only the difference; the same or fewer stars pay nothing more. Returns what
    /// was paid now. (threeStarBonus is unused since then; the parameter stays for the callers.)
    public int RecordLevelStars(int levelIndex, int stars, int threeStarBonus)
    {
        if (currentSession == null || !currentSession.isActive || levelIndex < 0) return 0;
        if (currentSession.levelStars == null) currentSession.levelStars = new List<int>();
        if (currentSession.starBonusPaidDays == null) currentSession.starBonusPaidDays = new List<int>();
        if (currentSession.starBonusPaid == null) currentSession.starBonusPaid = new List<int>();
        while (currentSession.levelStars.Count <= levelIndex) currentSession.levelStars.Add(0);
        while (currentSession.starBonusPaid.Count <= levelIndex) currentSession.starBonusPaid.Add(0);
        var hadThree = currentSession.levelStars.Contains(3);         // before today's result goes in
        var firstFill = !currentSession.journalFilled;
        currentSession.levelStars[levelIndex] = Mathf.Max(currentSession.levelStars[levelIndex], stars);
        EarnJournal(JournalOpen, levelIndex + 1);                      // the journal: the first finished day, the first three stars
        if (Chapter.Of(levelIndex) == 3)                               // chapter 3's own pages: its first day, its tenth day (23 December 2026)
        {
            EarnJournal(JournalC3Open, levelIndex + 1);
            if (levelIndex - Chapter.FirstDay(3) + 1 >= 10) EarnJournal(JournalC3Book, levelIndex + 1);
        }
        if (stars >= 3)
        {
            // A save's first fill (FillJournal, run by the line above) reads today's stars too and files "three stars" as
            // a page the save already had, so it never showed itself: three stars on the very first day gave two pages
            // in the journal and only "Opening day" popped up (owner's test, 29 November 2026). When today is the first
            // three-star day, that guess goes and the page is earned for real.
            if (firstFill && !hadThree) currentSession.journal.RemoveAll(e => e.StartsWith(JournalStar3 + "|"));
            EarnJournal(JournalStar3, levelIndex + 1);
        }
        // a day that had the old three-star bonus (100) is fully paid
        var paid = currentSession.starBonusPaidDays.Contains(levelIndex) ? int.MaxValue / 2 : currentSession.starBonusPaid[levelIndex];
        var bonus = Mathf.Max(0, LevelManager.StarBonus(stars) - paid);
        if (bonus > 0)
        {
            currentSession.starBonusPaid[levelIndex] = paid + bonus;
            currentSession.totalScore = RoundToCents(currentSession.totalScore + bonus);
            OnTotalScoreChanged?.Invoke(currentSession.totalScore);
        }
        SaveSession();
        return bonus;
    }

    public int GetLevelsCompleted() => currentSession != null ? currentSession.levelsCompleted : 0;

    /// Days finished in a chapter (1-based).
    public int DaysDoneIn(int chapter)
    {
        if (currentSession == null || chapter < 1 || chapter > Chapter.DaysPerChapter.Length) return 0;
        var run = Mathf.Clamp(currentSession.levelsCompleted - Chapter.FirstDay(chapter), 0, Chapter.DaysIn(chapter));
        var own = currentSession.chapterDone != null && chapter - 1 < currentSession.chapterDone.Count ? currentSession.chapterDone[chapter - 1] : 0;
        return Mathf.Clamp(Mathf.Max(run, own), 0, Chapter.DaysIn(chapter));
    }
    public bool IsDayDone(int dayIndex) { var ch = Chapter.Of(dayIndex); return dayIndex - Chapter.FirstDay(ch) < DaysDoneIn(ch); }
    /// The next day to play in a chapter (its last day once all are done).
    public int NextDayIn(int chapter) => Chapter.FirstDay(chapter) + Mathf.Min(DaysDoneIn(chapter), Chapter.DaysIn(chapter) - 1);

    // Add this to SessionManager.cs
    public void SetCurrentLevel(int levelIndex)
    {
        if (currentSession != null && currentSession.isActive)
        {
            currentSession.currentLevel = levelIndex;
            SaveSession();
            Debug.Log($"Session current level set to {levelIndex}");
        }
    }

    public void CompleteSession()
    {
        if (currentSession != null)
        {
            currentSession.isActive = false;
            SaveSession();

            Debug.Log($"Session completed! Final score: {currentSession.totalScore}");

            // Notify that session is complete
            OnSessionCompleted?.Invoke();
        }
    }

    public bool HasActiveSession()
    {
        return currentSession != null && currentSession.isActive;
    }

    public void MarkTutorialSeen()
    {
        if (currentSession == null) return;
        currentSession.tutorialSeen = true;
        SaveSession();
    }

    public float GetTotalScore()
    {
        return currentSession != null ? currentSession.totalScore : 0;
    }

    public int GetCurrentLevelIndex()
    {
        return currentSession != null ? currentSession.currentLevel : 0;
    }

    public SessionData GetCurrentSession()
    {
        return currentSession;
    }

    // NEW: Public method for LevelManager to register itself
    public void RegisterLevelManager(LevelManager manager)
    {
        levelManager = manager;
        Debug.Log("LevelManager registered with SessionManager");
    }


    private void SaveSession()
    {
        if (currentSession != null)
        {
            currentSession.SyncUpgradesToLists();
            var jsonData = JsonUtility.ToJson(currentSession);
            PlayerPrefs.SetString(SESSION_SAVE_KEY, jsonData);
            PlayerPrefs.Save();

            Debug.Log("Session saved");
        }
    }

    private void LoadSession()
    {
        if (PlayerPrefs.HasKey(SESSION_SAVE_KEY))
        {
            var jsonData = PlayerPrefs.GetString(SESSION_SAVE_KEY);
            try
            {
                currentSession = JsonUtility.FromJson<SessionData>(jsonData);
                Debug.Log("Session loaded successfully");

                if (currentSession.purchasedCharacters == null)
                    currentSession.purchasedCharacters = new List<string> { "Girl", "Boy", "Kid" };
                if (currentSession.purchasedDecor == null) currentSession.purchasedDecor = new List<string>();
                if (currentSession.kitchenDecor == null) currentSession.kitchenDecor = new List<string>();
                if (currentSession.kitchenDecorVersion < 1)
                {
                    // a game begun before the kitchen's decorations were sold has always had them: it keeps them
                    currentSession.kitchenDecorVersion = 1;
                    if (currentSession.levelsCompleted >= 1 || currentSession.tutorialSeen) foreach (var d in KitchenDecor.Names) if (!currentSession.kitchenDecor.Contains(d)) currentSession.kitchenDecor.Add(d);
                }

                currentSession.SyncUpgradesFromLists();
                // No cents at all (owner, 26 November 2026): a save from before can hold some; they are dropped once, here.
                // Everything added since is whole dollars (ScoreManager rounds tips and replay pay), so they never come back.
                currentSession.totalScore = Mathf.Floor(currentSession.totalScore + 0.001f);
                if (currentSession.levelStars == null) currentSession.levelStars = new List<int>();
                if (currentSession.starBonusPaidDays == null) currentSession.starBonusPaidDays = new List<int>();
                if (currentSession.starBonusPaid == null) currentSession.starBonusPaid = new List<int>();
                if (currentSession.enabledFoodItems == null)   // a save from before the menu book: everything bought is on
                    currentSession.enabledFoodItems = new List<string>(currentSession.purchasedFoodItems ?? new List<string>());
                // Apple is a starting food since 25 October 2026 and its shop card is gone: a save from before gets it,
                // bought and on, or it could never be had again (owner, 25 October night: no apple in build 12 on an old save)
                if (currentSession.purchasedFoodItems != null && !currentSession.purchasedFoodItems.Contains("Apple"))
                {
                    currentSession.purchasedFoodItems.Add("Apple");
                    if (!currentSession.enabledFoodItems.Contains("Apple")) currentSession.enabledFoodItems.Add("Apple");
                    Debug.Log("Apple added to an older save (starting food since 25 October)");
                }
                // NEW: Handle legacy sessions without saved positions
                if (currentSession.savedFoodPositions == null)
                {
                    currentSession.savedFoodPositions = new List<SessionData.FoodItemPosition>();
                    Debug.Log("Initialized savedFoodPositions for legacy session");
                }
                // chapters of 10 days and recipes by day (18 December 2026): an older save is moved over once, and
                // every recipe whose day is already finished is the player's
                var moved = currentSession.flowVersion < 1 || currentSession.payVersion < 1 || currentSession.daysVersion < 2 || currentSession.openVersion < 1 || currentSession.cupsVersion < 1;
                // A save from before the chapters of 20 days: the older steps were written for chapters of 12, 12 and 15
                // days and count in them; then the save moves to 20 days once (27 December 2026)
                var older = currentSession.daysVersion < 2;
                if (older) Chapter.CountInTwelveDays(true);
                try
                {
                    MigrateLiveToTwelveDays();
                    MigrateToRecipeFlow();
                    MigrateToTwelveDays();
                    MigrateToDayPay();
                    KeepOpenChapters();
                    KeepIceCreamCups();
                }
                finally { Chapter.CountInTwelveDays(false); }
                MigrateToTwentyDays();
                var before = currentSession.purchasedFoodItems != null ? currentSession.purchasedFoodItems.Count : 0;
                GrantPassedRecipes();
                var gift = GiveTestMoney();
                // A game that spent a test build's 100 stars and is now opened by the store game (a tester's phone after the
                // release) would show 0 stars and lose the next ones it earns to the hidden debt: the debt is forgiven once
                // (23 December 2026). A store player never has one.
                if (!Chapter.TestBuild && !Application.isEditor)
                {
                    var owed = currentSession.starsSpent - (GetTotalStars() + currentSession.starsBought + currentSession.starsGranted + currentSession.starsFromCoins);
                    if (owed > 0) { currentSession.starsGranted += owed; gift = true; }
                }
                if (gift || moved || (currentSession.purchasedFoodItems != null && currentSession.purchasedFoodItems.Count != before)) SaveSession();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load session: {e.Message}");
                currentSession = null;
            }
        }
        else
        {
            currentSession = null;
        }
    }


    #region SHOP SYSTEM METHODS

    // Purchase a food item
    public bool PurchaseFoodItem(string foodType)
    {
        if (currentSession == null) return false;

        if (!currentSession.purchasedFoodItems.Contains(foodType))
        {
            currentSession.purchasedFoodItems.Add(foodType);
            var list = EnabledList(); string why;
            if (list != null && !list.Contains(foodType) && CanEnableFood(foodType, out why)) list.Add(foodType);   // on by default
            SaveSession();
            OnFoodItemPurchased?.Invoke(foodType);
            Debug.Log($"Purchased food item: {foodType}");
            return true;
        }

        Debug.Log($"Food item already purchased: {foodType}");
        return false;
    }

    // Purchase a character
    /// Decor bought in the shop (the flower pots). Each pot bought raises every customer's patience by 15 percent.
    public const float PatiencePerDecor = 0.15f;

    public bool IsDecorPurchased(string decorName)
    {
        var s = GetCurrentSession(); if (s == null) return false;
        if (decorName == CookieShop.Oven && OvensOwned >= 3) return true;   // three ovens from the old card (before 23 December 2026 evening): the third oven is had
        if (KitchenDecor.Is(decorName) || CookieShop.Is(decorName) || CabinDecor.Is(decorName) || Chapter2Shop.Is(decorName)) return s.kitchenDecor != null && s.kitchenDecor.Contains(decorName);
        return s.purchasedDecor != null && s.purchasedDecor.Contains(decorName);
    }

    public void MarkTutorial2Seen() { if (currentSession == null) return; currentSession.tutorial2Seen = true; SaveSession(); }
    public bool Chapter2GiftDue => currentSession != null && currentSession.isActive && !currentSession.chapter2GiftSeen;
    public void MarkChapter2GiftSeen() { if (currentSession == null || currentSession.chapter2GiftSeen) return; currentSession.chapter2GiftSeen = true; SaveSession(); }

    public bool ArrangeTutorialDue => currentSession != null && currentSession.isActive && !currentSession.arrangeTutorialSeen;
    public void MarkArrangeTutorialSeen() { if (currentSession == null || currentSession.arrangeTutorialSeen) return; currentSession.arrangeTutorialSeen = true; SaveSession(); }

    /// The menu lesson, on the first menu a player meets: day 2 (day 1 has no arrangement, so no menu). A save from before
    /// the lesson has no flag, so it also needs a player who has finished at most day 1 and never touched the menu
    /// (every bought food on, no sticker moved): someone who has used the menu is not taught it.
    public bool MenuTutorialDue => false;   // no menu to choose since 18 December 2026, so no lesson (it taught taking a food off and adding it back)
    public void MarkMenuTutorialSeen() { if (currentSession == null || currentSession.menuTutorialSeen) return; currentSession.menuTutorialSeen = true; SaveSession(); }

    /// A one-time lesson (DayLessons) already shown in this game.
    public bool LessonSeen(string id) => currentSession != null && currentSession.lessonsSeen != null && currentSession.lessonsSeen.Contains(id);
    public void MarkLessonSeen(string id)
    {
        if (currentSession == null || string.IsNullOrEmpty(id) || LessonSeen(id)) return;
        if (currentSession.lessonsSeen == null) currentSession.lessonsSeen = new List<string>();
        currentSession.lessonsSeen.Add(id); SaveSession();
    }

    /// Something was just bought: new on the cookie book, and new in the next arrangement.
    public void NoteNew(string key)
    {
        if (currentSession == null || string.IsNullOrEmpty(key)) return;
        if (currentSession.newThings == null) currentSession.newThings = new List<string>();
        if (currentSession.newInBook == null) currentSession.newInBook = new List<string>();
        if (!currentSession.newThings.Contains(key)) currentSession.newThings.Add(key);
        if (!currentSession.newInBook.Contains(key)) currentSession.newInBook.Add(key);
        SaveSession();
        if (key == "Upgrade:CoffeeMachine") EarnJournal(JournalMachine);   // a journal page for the bigger machine
        if (key == "Decor:" + KitchenSpeed.ItemName) EarnJournal(JournalKitchen);   // and one for the kitchen upgrade
    }
    // --- The journal (owner, 19 November 2026: a milestone journal in the book; "for journal events, let's do opening
    // day, three stars, first ice cream, baking strawberry cake, decorating choux", then "add a journal event for upgrade
    // coffee machine"; "we will add more later"). A page is earned once and stays, in the order earned. The pictures
    // are Resources/Journal/page_<id> (Store/ui/journal_2026-11-19/build_game.py). ------------------------------------
    public const string JournalOpen = "open", JournalStar3 = "star3", JournalIceCream = "icecream", JournalCake = "cake", JournalChoux = "choux", JournalMachine = "machine", JournalKitchen = "kitchen";
    /// Chapter 3's three pages (owner, 23 December 2026: "not for every new cookies ... 3 journal events for chapter 3,
    /// design and pick them yourself"): the first day in the winter cabin, the first hot cocoa served, chapter 3's tenth
    /// day (every cookie design made). Pictures: Store/ui/journal_2026-12-23_ch3.
    public const string JournalC3Open = "c3open", JournalCocoa = "cocoa", JournalC3Book = "c3book";

    /// Earns a journal page (once). day: the day it happened, 1-based; below 0 = the day being played.
    public bool EarnJournal(string id, int day = -1)
    {
        if (currentSession == null || !currentSession.isActive || string.IsNullOrEmpty(id)) return false;
        // a save from before the journal is filled first; what that filling guessed for THIS page (the thing is already
        // in the save at this moment) gives way to the real entry, with its day, marked new
        var wasFilled = currentSession.journalFilled;
        FillJournal();
        if (!wasFilled) currentSession.journal.RemoveAll(e => e.StartsWith(id + "|"));
        foreach (var e in currentSession.journal) if (e.StartsWith(id + "|")) return false;
        if (day < 0) day = currentSession.currentLevel + 1;   // the day being played (levelsCompleted + 1 until chapter 2 could open after day 9: a first ice cream on day 13 was filed as day 10)
        currentSession.journal.Add(id + "|" + day);
        if (currentSession.journalNew == null) currentSession.journalNew = new List<string>();
        currentSession.journalNew.Add(id);
        SaveSession();
        return true;
    }

    /// The journal's pages, oldest first, each "id|day".
    public List<string> JournalPages() { if (currentSession == null) return new List<string>(); FillJournal(); return currentSession.journal; }
    /// The new pages that have not shown themselves yet (they do so in the shop, once each), oldest first.
    public List<string> JournalPagesToShow()
    {
        var due = new List<string>(); if (currentSession == null || currentSession.journalNew == null) return due;
        foreach (var id in currentSession.journalNew) if (currentSession.journalShown == null || !currentSession.journalShown.Contains(id)) due.Add(id);
        return due;
    }
    public void MarkJournalShown(string id)
    {
        if (currentSession == null || string.IsNullOrEmpty(id)) return;
        if (currentSession.journalShown == null) currentSession.journalShown = new List<string>();
        if (!currentSession.journalShown.Contains(id)) { currentSession.journalShown.Add(id); SaveSession(); }
    }
    public bool AnyNewJournal => currentSession != null && currentSession.journalNew != null && currentSession.journalNew.Count > 0;
    public void ClearNewJournal() { if (currentSession == null || currentSession.journalNew == null || currentSession.journalNew.Count == 0) return; currentSession.journalNew.Clear(); SaveSession(); }

    /// A save from before the journal gets, once, the pages it has plainly earned already: opening day when a day is
    /// finished, three stars when a day has them, and the foods and the machine it owns (day unknown for those).
    private void FillJournal()
    {
        if (currentSession.journal == null) currentSession.journal = new List<string>();
        if (currentSession.journalFilled) return;
        currentSession.journalFilled = true;
        if (currentSession.levelsCompleted < 1) return;
        var j = currentSession.journal;
        j.Add(JournalOpen + "|1");
        if (currentSession.levelStars != null) { var d = currentSession.levelStars.IndexOf(3); if (d >= 0) j.Add(JournalStar3 + "|" + (d + 1)); }
        if (IsFoodItemPurchased("Cake")) j.Add(JournalCake + "|0");
        if (IsFoodItemPurchased("Choux")) j.Add(JournalChoux + "|0");
        if (GetFoodUpgradeLevel("CoffeeMachine") >= 2) j.Add(JournalMachine + "|0");
        if (OwnsStarItem(KitchenSpeed.ItemName)) j.Add(JournalKitchen + "|0");
        if (IsFoodItemPurchased("IceCream")) j.Add(JournalIceCream + "|0");
    }

    public bool IsNewToArrange(string key) => currentSession != null && currentSession.newThings != null && currentSession.newThings.Contains(key);
    /// The day has started: what was new has its place. A food that is away today (an early day played again) stays new.
    public void ClearNewToArrange() { if (currentSession == null || currentSession.newThings == null || currentSession.newThings.Count == 0) return; currentSession.newThings.RemoveAll(k => k == null || !ComesLater(k.Substring(k.IndexOf(':') + 1))); SaveSession(); }
    public bool IsNewInBook(string key) => currentSession != null && currentSession.newInBook != null && currentSession.newInBook.Contains(key);
    public bool AnyNewInBook => currentSession != null && currentSession.newInBook != null && currentSession.newInBook.Count > 0;
    public void ClearNewInBook() { if (currentSession == null || currentSession.newInBook == null || currentSession.newInBook.Count == 0) return; currentSession.newInBook.Clear(); SaveSession(); }
    /// Only these have been looked at (one part of the book: the cookies, or the staff); the other part keeps its labels.
    public void ClearNewInBook(List<string> keys)
    {
        if (currentSession == null || currentSession.newInBook == null || keys == null) return;
        var before = currentSession.newInBook.Count; currentSession.newInBook.RemoveAll(k => keys.Contains(k));
        if (currentSession.newInBook.Count != before) SaveSession();
    }

    /// The candy jar (owner, 26 October 2026): a shop purchase adds three, with no upper limit since 26 November 2026 (the jar PICTURE is full at nine, CandyJar.Full, and a number on the jar gives the count); a tap on the jar uses one
    public int Candies => currentSession != null ? currentSession.candies : 0;
    public bool BuyCandies()
    {
        if (currentSession == null) return false;
        currentSession.candies += CandyJar.PerPurchase; SaveSession(); return true;   // no cap (owner, 26 November 2026): every buy adds three, the jar shows the count
    }
    /// Day 3's gift (CandyGift): the jar's count set, and the gift marked seen
    public void SetCandies(int n) { if (currentSession == null) return; currentSession.candies = Mathf.Max(0, n); SaveSession(); }
    public void MarkCandyGiftSeen() { if (currentSession == null || currentSession.candyGiftSeen) return; currentSession.candyGiftSeen = true; SaveSession(); }
    public void UseCandy() { if (currentSession == null || currentSession.candies <= 0) return; currentSession.candies--; SaveSession(); }

    public bool PurchaseDecor(string decorName)
    {
        if (currentSession == null) return false;
        if (KitchenDecor.Is(decorName) || CabinDecor.Is(decorName))
        {
            // a kitchen decoration, or one of the cabin's (24 December 2026): its own list (no patience), new until the next day starts
            if (currentSession.kitchenDecor == null) currentSession.kitchenDecor = new List<string>();
            if (currentSession.kitchenDecor.Contains(decorName)) return false;
            currentSession.kitchenDecor.Add(decorName);
            NoteNew("Decor:" + decorName);   // saves
            return true;
        }
        if (CookieShop.Is(decorName) || Chapter2Shop.Is(decorName))
        {
            // chapter 3's cookie upgrades and chapter 2's two (27 December 2026): the looks-only list too (no patience)
            if (currentSession.kitchenDecor == null) currentSession.kitchenDecor = new List<string>();
            if (currentSession.kitchenDecor.Contains(decorName)) return false;
            currentSession.kitchenDecor.Add(decorName);
            // the third oven (23 December 2026 evening): the oven level the old oven card counted
            if (decorName == CookieShop.Oven) { if (currentSession.foodUpgradeLevels == null) currentSession.foodUpgradeLevels = new Dictionary<string, int>(); currentSession.foodUpgradeLevels["Oven"] = 3; }
            SaveSession();
            return true;
        }
        if (currentSession.purchasedDecor == null) currentSession.purchasedDecor = new List<string>();
        if (currentSession.purchasedDecor.Contains(decorName)) return false;
        currentSession.purchasedDecor.Add(decorName);
        SaveSession();
        Debug.Log($"Purchased decor: {decorName}");
        return true;
    }

    /// 1.0 with no decor, 1.15 with one pot, 1.30 with two: multiplies the order time of every customer
    public float PatienceMultiplier
    {
        get { var s = GetCurrentSession(); var n = s != null && s.purchasedDecor != null ? s.purchasedDecor.Count : 0; return 1f + PatiencePerDecor * n; }
    }

    public bool PurchaseCharacter(string characterName)
    {
        if (currentSession == null) return false;

        if (!currentSession.purchasedCharacters.Contains(characterName))
        {
            currentSession.purchasedCharacters.Add(characterName);
            SaveSession();
            Debug.Log($"Purchased character: {characterName}");
            return true;
        }

        Debug.Log($"Character already purchased: {characterName}");
        return false;
    }

    #endregion

    // Deduct score for purchases
    public bool DeductScore(int amount)
    {
        if (currentSession == null) return false;

        if (CanAfford(amount))
        {
            currentSession.totalScore = RoundToCents(currentSession.totalScore - amount);
            SaveSession();
            OnTotalScoreChanged?.Invoke(currentSession.totalScore);
            Debug.Log($"Deducted {amount} points. New total: {currentSession.totalScore}");
            return true;
        }

        Debug.Log($"Cannot deduct {amount} points - insufficient score ({currentSession.totalScore})");
        return false;
    }

    // ADD these methods to SessionManager class:

    public bool UpgradeFood(string foodType, int cost = 0)
    {
        if (currentSession == null) return false;


        if (cost > 0 && !DeductScore(cost)) return false;

        if (!currentSession.foodUpgradeLevels.ContainsKey(foodType))
            currentSession.foodUpgradeLevels[foodType] = 1;

        currentSession.foodUpgradeLevels[foodType]++;
        SaveSession();

        Debug.Log($"Upgraded {foodType} to level {currentSession.foodUpgradeLevels[foodType]}");
        return true;
    }

    public int GetFoodUpgradeLevel(string foodType)
    {
        if (currentSession?.foodUpgradeLevels?.ContainsKey(foodType) == true)
            return currentSession.foodUpgradeLevels[foodType];
        return 1;
    }

    public Dictionary<string, int> GetAllFoodUpgradeLevels()
    {
        return currentSession?.foodUpgradeLevels ?? new Dictionary<string, int>();
    }

    /// The top level of an upgrade: the coffee pair go to 3; the ice cream station has one step, two more flavours (22 October)
    public static int MaxUpgradeLevel(string foodType) => foodType == IceCreamStation.CupUpgrade ? 1 + IceCreamStation.DishesFull - IceCreamStation.DishesStart : foodType == "IceCream" || foodType == "Oven" ? 2 : 3;   // the oven card sells the second oven; the third is chapter 3's "Third oven" card since 23 December 2026 evening (PurchaseDecor)

    /// How many ovens the player owns, 1 to 3 (owner, 25 October 2026): the "Oven" upgrade level. One at the start; the
    /// shop's OvenUpgrade card adds the second and the third. A save from before (no "Oven" level) keeps as many ovens as
    /// it had oven foods bought, one at least, so nobody loses an oven they were baking in.
    public int OvensOwned
    {
        get
        {
            if (currentSession == null) return 1;
            if (currentSession.foodUpgradeLevels == null || !currentSession.foodUpgradeLevels.ContainsKey("Oven"))
            {
                var had = 0;
                foreach (var f in currentSession.purchasedFoodItems ?? new List<string>()) if (StationOf(f) == "Oven") had++;
                var n = Mathf.Clamp(had, 1, 3);
                if (currentSession.foodUpgradeLevels != null) { currentSession.foodUpgradeLevels["Oven"] = n; SaveSession(); }
                return n;
            }
            return Mathf.Clamp(currentSession.foodUpgradeLevels["Oven"], 1, 3);
        }
    }

    public bool CanUpgradeFood(string foodType, int maxLevel = 0)
    {
        if (maxLevel <= 0) maxLevel = MaxUpgradeLevel(foodType);
        var currentLevel = GetFoodUpgradeLevel(foodType);
        return currentLevel < maxLevel;
    }

    // Called when the application is paused/closed
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) SaveSession();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) SaveSession();
    }
}