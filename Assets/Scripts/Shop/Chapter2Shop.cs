using UnityEngine;

/// Chapter 2's two shop upgrades of 27 December 2026 (owner: "Let's ship the ice cream cups upgrades and faster waffle
/// machine and cookie batch. This is a three updates we have for chapter 2"; "shop item add a bigger batch of cookies (the
/// cookies in chapter 2, not chapter 3) so each batch is 6 after the upgrads, in the shop item icon, to difficiate, make
/// cookie in this shop item heart shaped"; "also have a upgrade for faster waffle machine"). The third, the ice cream
/// cups, is its own card (ShopManager.EnsureIceCupCard). Coin cards cloned from the Candies card, bought once, kept in the
/// save's looks-only list like chapter 3's upgrades (SessionManager.PurchaseDecor: they add no patience). A bought
/// upgrade works on every day, a replayed one too. The prices are set by the play tests: Docs/balance-20-days.md.
public static class Chapter2Shop
{
    public struct Def { public string name, shownName, words, icon; public int price; }
    public const string Waffle = "C2ShopWaffle", Batch = "C2ShopBatch";
    public static readonly Def[] Defs =
    {
        new Def { name = Waffle, price = 500, shownName = "Faster waffles", words = "The waffle machine\nbakes faster.", icon = "Cookies/C2ShopWaffle" },
        new Def { name = Batch,  price = 420, shownName = "Bigger batch",   words = "Six cookies\nin every bake.",      icon = "Cookies/C2ShopBatch" },
    };
    public static bool Is(string name) => name == Waffle || name == Batch;
    public static bool Owned(string name) => SessionManager.Instance != null && SessionManager.Instance.IsDecorPurchased(name);
    /// The table waffle machine's bake: 6 s, 4 s with the upgrade.
    public const float WaffleBase = 6f, WaffleFast = 4f;
    public static float WaffleSeconds => Owned(Waffle) ? WaffleFast : WaffleBase;
    /// Cookies a bake puts on the plate: 3, 6 with the upgrade (the plate holds 6 either way).
    public const int BatchBase = 3, BatchBig = 6;
    public static int CookiesPerBake => Owned(Batch) ? BatchBig : BatchBase;
    /// The cookie batch card waits for the cookies (chapter 2's day 6, SessionManager.RecipeDays).
    public static int CookiesDay { get { foreach (var r in SessionManager.RecipeDays) if (r.food == "Cookies") return r.day; return 6; } }
}
