using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Chapter 3's "how it is made" demos (owner, 24 December 2026: "make sure the animation are there to show how each
/// new cookie type is being made whenever they are unlocked", after asking the same for every new recipe: "use a hand
/// to click on wherever the player needs to interact with ... there's not gonna be any hand during the animation
/// because it's automatic").
///
/// After a day's "New cookie!" cards, each new cookie is made once on the decorating board: the hand takes a cookie
/// from its tray, then for every step taps the cream (or the jar) and the cookie, and the bag or the jar does its work
/// by itself, with the game's own code (TapTray, TapTool, TapBoard). Hot cocoa on its day: the hand taps the cocoa bag,
/// the bag pours and the spoon stirs. Nothing can be tapped meanwhile; the clock and the door wait (tutHold). When a
/// demo ends its cookie is gone and the tray, the mug and the bag are as before: the demo changes nothing in the day.
/// The hand and its sheet are RecipeDemo's.
public partial class Chapter3Proto
{
    /// Off: the cards alone, as before 24 December 2026.
    public static bool DemoOn = true;
    public static bool DemoRunning { get; private set; }
    /// For the play-test scripts: how many demos ran since start-up, and what the last one made.
    public static int DemosPlayed; public static string DemoLast = "";
    private int demoShape = -1, demoHad;    // the tray the demo took from, and what it held

    private IEnumerator NewDemo(List<string> pictures)
    {
        if (!DemoOn || !Real || pictures == null || pictures.Count == 0) yield break;
        DemoRunning = true; DemoLast = "";
        var wasRunning = running; var wasHold = tutHold;
        running = true; tutHold = true;     // the things answer the hand; the clock and the door wait
        RecipeDemo.Begin(); RecipeDemo.Pace = 2f;
        var steps = RecipeDemo.Safe(DemoSteps(pictures), Time.unscaledTime);
        while (steps.MoveNext()) yield return steps.Current;
        RecipeDemo.End();
        DemoTidy();
        running = wasRunning; tutHold = wasHold;
        DemoRunning = false; DemosPlayed++;
        if (SessionManager.Instance != null) SessionManager.Instance.MarkLessonSeen(NewSeenId(DayInChapter));   // once: a day tried again starts at once
    }

    /// A day's cards and demos are shown once, also when the day is tried again after no star or a Restart (24 December 2026)
    private static string NewSeenId(int day) => "c3new" + day;

    private IEnumerator DemoSteps(List<string> pictures)
    {
        yield return new WaitForSeconds(0.4f);
        foreach (var p in pictures)
        {
            RecipeDemo.Say(p == CocoaCard ? "Tap the cocoa bag, fill a mug" : "Take a cookie from the tray", true);
            yield return new WaitForSeconds(0.5f);
            if (p == CocoaCard) yield return DemoCocoa();
            else
            {
                var d = -1; for (var i = 0; i < Designs.Length; i++) if (StageName(Designs[i].shape, Designs[i].steps) == p) { d = i; break; }
                if (d >= 0) yield return DemoCookie(d);
            }
            yield return new WaitForSeconds(0.4f);
        }
    }

    private IEnumerator DemoCookie(int d)
    {
        var shape = Designs[d].shape; var recipe = Designs[d].steps;
        if (shape >= shapesOpen || trayRt[shape] == null || board[0] != null) { DemoLast += Designs[d].name + ":skipped "; yield break; }
        demoShape = shape; demoHad = tray[shape];
        if (tray[shape] <= 0) { tray[shape] = 1; DrawTray(shape); }
        yield return RecipeDemo.Tap(trayRt[shape], () => TapTray(shape));
        var c = board[0]; if (c == null) { DemoLast += Designs[d].name + ":noCookie "; DemoTidy(); yield break; }
        foreach (var ch in recipe)
        {
            var t = ch == 'j' ? ToolJar : ch - '0';
            if (t < 0 || t >= toolRt.Length || toolRt[t] == null || c.view == null) break;
            var topping = t == ToolJar ? "deco jar" : CreamName(t) + " cream";
            RecipeDemo.Say(c.steps.Length == 0 ? "Tap " + topping + ", then cookie" : "Now the " + topping, true);
            yield return RecipeDemo.Tap(toolRt[t], () => TapTool(t));
            yield return RecipeDemo.Tap(c.view, () => TapBoard(0));
            // no hand now: the bag or the jar works by itself
            yield return new WaitForSeconds((t == ToolJar ? SprinkleSeconds : FloodSeconds) + 2f * ToolFlySeconds + 0.1f);
        }
        DemoLast += Designs[d].name + ":" + c.steps + (Finished(c) == d ? ":done " : ":notDone ");
        if (c.view != null) StartCoroutine(Pop(c.view));   // done: the cookie hops
        yield return new WaitForSeconds(0.9f);
        DemoTidy();
    }

    private IEnumerator DemoCocoa()
    {
        if (!CocoaOn || cocoaImg == null || mugImg[0] == null || mugFull[0] || mugStir[0] || cocoa <= 0) { DemoLast += "cocoa:skipped "; yield break; }
        var had = cocoa;
        yield return RecipeDemo.Tap(cocoaImg.rectTransform, () => TapCocoa(-1));
        yield return new WaitForSeconds(CocoaPourSeconds + CocoaStirSeconds + 0.5f);   // no hand: the bag pours, the spoon stirs
        DemoLast += mugFull[0] ? "cocoa:done " : "cocoa:notDone ";
        yield return new WaitForSeconds(0.9f);
        mugFull[0] = mugStir[0] = false; cocoa = had; DrawDrinks();   // the demo's cup is not the day's: an empty mug and a full bag again
    }

    /// The demo's cookie off the board, the tray as it was, no tool in hand.
    private void DemoTidy()
    {
        if (!DemoRunning) return;
        for (var s = 0; s < board.Length; s++)
        {
            var c = board[s]; if (c == null) continue;
            FinishAnim(c); board[s] = null; if (c.view != null) Destroy(c.view.gameObject);
        }
        if (demoShape >= 0 && demoShape < tray.Length) { tray[demoShape] = demoHad; DrawTray(demoShape); }
        demoShape = -1;
        if (tool >= 0) { tool = -1; ShowTool(); }
    }
}
