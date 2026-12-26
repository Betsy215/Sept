using UnityEngine;

/// The day clock on the table in chapters 1 and 2 (owner, 25 December 2026: "I wanna put this clock also in chapter one and
/// two, it will be together with the fixed item on the table, so the style should be the same, the positioning, the bottom of
/// it should line up with the other items"): chapter 3's house clock (Chapter3Proto.ShelfClock) without its snow, in the back
/// row left of the hen. A wooden cabin since the owner's second look ("i like the wooden cabin ... don't use white wall"). The hand goes round once a day, the part of the day that is gone is tinted. No taps.
/// Built by Ensure() from LevelManager.Start; TableBackRowAlign puts its foot on the row's line. Pictures:
/// Resources/Decor/table_clock and table_clock_hand, painted by Store/kitchen_redraw_2026-12-25/clock.py.
public class TableClock : MonoBehaviour
{
    public const float LeftOfHen = 0.725f, X = -1.17f, Scale = 0.345f;                    // middle to middle, set by TableBackRowAlign (X until then); size of the 347 x 397 picture at 200 px a unit
    private static readonly Vector2 Dial = new Vector2(-0.5f, -38.5f) / 200f;            // the dial's middle from the picture's middle
    private const float FaceRadius = 79f / 200f; private const int Steps = 72;
    private static readonly Color Gone = new Color(72f / 255f, 86f / 255f, 140f / 255f, 0.42f);   // chapter 3's shelfclock_passed

    private LevelManager level; private Transform hand; private Mesh gone; private float shown = -1f;
    public SpriteRenderer Body { get; private set; }

    public static void Ensure(LevelManager level)
    {
        if (SessionManager.CurrentChapter >= 3 || FindObjectOfType<TableClock>() != null) return;   // chapter 3's hangs on its shelf
        var decor = GameObject.Find("TableDecor"); var pot = decor != null ? decor.transform.Find("PotFlowers") : null; var like = pot != null ? pot.GetComponent<SpriteRenderer>() : null;
        var body = Resources.Load<Sprite>("Decor/table_clock"); var handPic = Resources.Load<Sprite>("Decor/table_clock_hand");
        if (like == null || body == null || handPic == null) return;
        var go = new GameObject("TableClock"); go.transform.SetParent(decor.transform, false);
        go.transform.position = new Vector3(X, like.transform.position.y, like.transform.position.z); go.transform.localScale = Vector3.one * Scale;
        var c = go.AddComponent<TableClock>(); c.level = level;
        c.Body = Part(go.transform, body, like, 0, Vector2.zero);
        // the part of the day that is gone: a wedge from twelve o'clock, between the face and the hand
        var w = new GameObject("Gone", typeof(MeshFilter), typeof(MeshRenderer)); w.transform.SetParent(go.transform, false); w.transform.localPosition = Dial;
        c.gone = new Mesh { name = "TableClockGone" }; w.GetComponent<MeshFilter>().sharedMesh = c.gone;
        var mr = w.GetComponent<MeshRenderer>(); mr.sharedMaterial = like.sharedMaterial; mr.sortingLayerID = like.sortingLayerID; mr.sortingOrder = like.sortingOrder + 1;
        c.hand = Part(go.transform, handPic, like, 2, Dial).transform;
        c.Turn();
    }

    private static SpriteRenderer Part(Transform parent, Sprite s, SpriteRenderer like, int over, Vector2 at)
    {
        var g = new GameObject(s.name, typeof(SpriteRenderer)); g.transform.SetParent(parent, false); g.transform.localPosition = at;
        var r = g.GetComponent<SpriteRenderer>(); r.sprite = s; r.sortingLayerID = like.sortingLayerID; r.sortingOrder = like.sortingOrder + over; return r;
    }

    private void Update() => Turn();
    private void OnDestroy() { if (gone != null) Destroy(gone); }

    private void Turn()
    {
        var day = level != null ? level.DayDuration : 0f;
        var share = level != null && level.DayStarted && day > 0f ? Mathf.Clamp01(1f - level.DayTimeLeft / day) : 0f;
        if (Mathf.Abs(share - shown) < 0.0005f) return;
        shown = share; hand.localRotation = Quaternion.Euler(0f, 0f, -360f * share);
        var n = Mathf.CeilToInt(share * Steps); var v = new Vector3[n + 2]; var col = new Color[n + 2]; var uv = new Vector2[n + 2]; var tri = new int[n * 3];
        for (var i = 0; i <= n; i++) { var a = 2f * Mathf.PI * Mathf.Min(share, (float)i / Steps); v[i + 1] = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f) * FaceRadius; }
        for (var i = 0; i < n; i++) { tri[3 * i] = 0; tri[3 * i + 1] = i + 1; tri[3 * i + 2] = i + 2; }
        for (var i = 0; i < col.Length; i++) { col[i] = Gone; uv[i] = new Vector2(0.5f, 0.5f); }
        gone.Clear(); gone.vertices = v; gone.colors = col; gone.uv = uv; gone.triangles = tri; gone.RecalculateBounds();
    }
}
