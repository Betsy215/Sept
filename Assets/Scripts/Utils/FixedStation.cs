using UnityEngine;

/// The chapter's fixed food has its own place on the table (owner, 16 October): the coffee machine and its cups sit
/// on a small wooden station at the bottom left, with some air from the left and the bottom edges, and cannot be
/// dragged. Chapter 2's ice cream will use the same station once it exists. Built at runtime by GamePhaseManager at
/// the start of every arrangement phase; saved positions never apply to the fixed items.
public static class FixedStation
{
    public const float MarginLeft = 0.22f;     // world units beyond the table's own padding
    public const float MarginBottom = 0.18f;
    public const float Gap = 0.18f;            // between the machine and the cups
    /// A new game's coffee station stands this far above the bottom-left corner, about the middle of the table's height
    /// (owner, 29 November 2026: "move the three default items up on table, around the center"). The bread and apple
    /// baskets' default places (GamePhaseManager.DefaultPlaces) are lifted by the same amount. A saved spot wins.
    public const float DefaultLift = 0.9f;
    /// Chapter 2's station starts this far under the table's top edge: under the hen and the candy jar
    public const float IceCreamTop = 0.32f;

    /// True for the table objects that belong to the chapter's fixed food
    public static bool IsFixed(Component c)
    {
        if (c == null) return false;
        var fixedFood = SessionManager.FixedFood.TryGetValue(SessionManager.CurrentChapter, out var f) ? f : null;
        if (string.IsNullOrEmpty(fixedFood)) return false;
        var item = c as ServeableItem; if (item != null) return item.GetFoodType() == fixedFood;
        return fixedFood == "Coffee" && c is CoffeeMachine;
    }

    /// The object the player drags to move the whole station: the coffee machine in chapter 1, the ice cream station itself in chapter 2
    public static bool IsHandle(Component c)
    {
        if (c == null) return false;
        if (c is CoffeeMachine) return true;
        var item = c as ServeableItem; return item != null && item.GetFoodType() == "IceCream" && IsFixed(c);
    }

    /// How far the coffee cups are off their place right now: they hang on the machine (StationGroup) and swing with its
    /// wiggle, not their own. Taken off what the save keeps, or the station creeps a little every morning (24 December 2026)
    public static Vector3 Swing(ServeableItem item)
    {
        if (!IsFixed(item) || IsHandle(item)) return Vector3.zero;
        var machine = Object.FindObjectOfType<CoffeeMachine>(); var d = machine != null ? machine.GetComponent<DraggableFood>() : null;
        // only the wiggle, a hundredth of a unit: in the first frame of the Day 0 tutorial the machine is still drawn at the
        // scene's place, a whole unit off, and that went into the save: the coffee stood higher each time the tutorial ran
        // and pushed the apples away (found 25 December 2026, never released)
        var off = d != null ? d.transform.position - d.RestPosition : Vector3.zero; return off.sqrMagnitude < 0.0025f ? off : Vector3.zero;
    }

    /// Places the fixed food's objects at the bottom left of the table and puts the station under them
    public static void Place(TableLayer table, ServeableItem[] items)
    {
        if (table == null) return;
        var fixedFood = SessionManager.FixedFood.TryGetValue(SessionManager.CurrentChapter, out var f) ? f : null;
        if (string.IsNullOrEmpty(fixedFood)) return;
        var bounds = table.InteractiveBounds; if (bounds.size.x <= 0f) return;

        ServeableItem food = null;
        if (items != null) foreach (var it in items) if (it != null && it.gameObject.activeInHierarchy && it.GetFoodType() == fixedFood) food = it;
        var machine = fixedFood == "Coffee" ? Object.FindObjectOfType<CoffeeMachine>() : null;
        if (food == null && machine == null) return;

        // the objects in a row from the left: the machine first, then the cups; each stands with its drawn feet on the
        // tray's board. The pictures have empty padding, so the drawn part is measured (fractions of the sprite box:
        // machine x 0.44 y 0.485 w 0.77 h 0.89; cups x 0.51 y 0.53 w 0.55 h 0.29, from the png alphas, 16 October)
        var x = bounds.min.x + MarginLeft;
        var floorY = bounds.min.y + MarginBottom;        // the tray's bottom edge (its front face and shadow included)
        var feetY = floorY + 0.16f;                       // where the objects stand, inside the tray
        var left = x; var right = x; var top = feetY;
        var row = new[] { machine != null ? machine.transform : null, food != null ? food.transform : null };
        var frac = new[] { new Vector4(0.44f, 0.485f, 0.77f, 0.89f), new Vector4(0.51f, 0.53f, 0.55f, 0.29f) };
        if (fixedFood == "IceCream") frac[1] = new Vector4(0.5f, 0.5f, 1f, 1f);          // the station box picture has no padding (17 October)
        for (var i = 0; i < row.Length; i++)
        {
            var t = row[i]; if (t == null) continue;
            var sr = t.GetComponent<SpriteRenderer>(); var b = sr != null ? sr.bounds : new Bounds(t.position, Vector3.one);
            var fr = frac[i];
            var dc = new Vector2(b.min.x + fr.x * b.size.x, b.min.y + fr.y * b.size.y);        // the drawn part's centre
            var halfW = fr.z * b.size.x / 2f; var halfH = fr.w * b.size.y / 2f;
            var dx = t.position.x - dc.x; var dy = t.position.y - dc.y;                       // the pivot's offset from the drawn centre
            var nudge = i == 1 && machine != null ? new Vector2(-0.10f, -0.06f) : Vector2.zero;   // the cups a little down and left, deeper on the tray (owner, 16 October)
            var target = new Vector3(x + halfW + dx + nudge.x, feetY + halfH + dy + nudge.y, t.position.z);
            var tdrag = t.GetComponent<DraggableFood>(); if (tdrag != null) tdrag.SetRestPosition(target); else t.position = target;
            right = x + 2f * halfW; top = Mathf.Max(top, feetY + 2f * halfH);
            x = right + Gap;
        }

        // the player's moved spot (owner, 18 October: "save the coffee station's moved spot"): the fixed food's own saved
        // position (UpdateFoodPositions saves every active item, the station among them) shifts the whole group, kept on the table
        if (food != null && SessionManager.Instance != null && SessionManager.Instance.HasSavedPositions())
        {
            var saved = SessionManager.Instance.GetCurrentSession().savedFoodPositions.Find(p => p.foodType == fixedFood);
            if (saved != null)
            {
                var shift = new Vector2(saved.x - food.transform.position.x, saved.y - food.transform.position.y);
                var sx = Mathf.Clamp(shift.x, bounds.min.x + 0.1f - left, bounds.max.x - 0.1f - right);
                var sy = Mathf.Clamp(shift.y, bounds.min.y + 0.1f - floorY, bounds.max.y - 0.1f - top);
                foreach (var t in row)
                {
                    if (t == null) continue;
                    var p = t.position + new Vector3(sx, sy, 0f); var d = t.GetComponent<DraggableFood>();
                    if (d != null) d.SetRestPosition(p); else t.position = p;
                }
                left += sx; right += sx; floorY += sy; top += sy;
            }
        }

        // no saved spot (a new game): the coffee station starts around the middle of the table, not in the corner
        var hasSpot = food != null && SessionManager.Instance != null && SessionManager.Instance.HasSavedPositions()
            && SessionManager.Instance.GetCurrentSession().savedFoodPositions.Find(p => p.foodType == fixedFood) != null;
        // only while the game has no saved places at all: a save loses its coffee spot whenever a chapter 2 day is played
        // (only that day's foods are kept), and such a player's station must not jump to the new place and push their
        // other foods (review, 30 November 2026); it falls back to the corner, as in the live version
        var noPlaces = SessionManager.Instance == null || !SessionManager.Instance.HasSavedPositions();
        if (fixedFood == "Coffee" && !hasSpot && noPlaces)
        {
            var up = Mathf.Min(DefaultLift, bounds.max.y - 0.1f - top);
            if (up > 0f)
            {
                foreach (var t in row)
                {
                    if (t == null) continue;
                    var p = t.position + new Vector3(0f, up, 0f); var d = t.GetComponent<DraggableFood>();
                    if (d != null) d.SetRestPosition(p); else t.position = p;
                }
                floorY += up; top += up;
            }
        }

        // the whole row above the bottom of the drag area (owner, 23 November 2026: the cups' box started about 10 pt
        // into the phone's home bar gap): the lowest box decides, the machine, the cups and the tray go up together
        if (fixedFood != "IceCream")
        {
            var lift = 0f;
            foreach (var t in row)
            {
                var d = t != null ? t.GetComponent<DraggableFood>() : null;
                if (d != null) lift = Mathf.Max(lift, bounds.min.y - d.RectBottom());
            }
            if (lift > 0f)
            {
                foreach (var t in row)
                {
                    if (t == null) continue;
                    var p = t.position + new Vector3(0f, lift, 0f); var d = t.GetComponent<DraggableFood>();
                    if (d != null) d.SetRestPosition(p); else t.position = p;
                }
                floorY += lift; top += lift;
            }
        }

        // the station: a wooden tray under the row, a little wider than it, its floor at the row's floor.
        // Chapter 2's ice cream box stands on its own (owner, 17 October: no board under it); an old tray object goes
        if (fixedFood == "IceCream")
        {
            var old = GameObject.Find("FixedStation"); if (old != null) old.SetActive(false);
            // the whole station (box, glasses, waffle machine) inside the area a drag allows, so its starting place is one it can be dragged back to
            var whole = food != null ? food.GetComponent<DraggableFood>() : null;
            // no spot of its own yet: the top centre of the table, just under the hen's row (owner, 25 December 2026: "It's kind
            // of close to the bottom of the table. I want you to move this up so it's on the top center"); it was the bottom left corner
            if (whole != null && !hasSpot)
            {
                whole.RectBottom();   // a fresh measure of the whole station: box, glasses, waffle machine
                var to = new Vector3(bounds.center.x - whole.CentreOffset.x, bounds.max.y - IceCreamTop - whole.HalfSize.y - whole.CentreOffset.y, food.transform.position.z);
                whole.SetRestPosition(to);
            }
            if (whole != null) whole.KeepRectOnTable();
            return;
        }
        var sprite = Resources.Load<Sprite>("Table/coffee_station");
        if (sprite == null) return;
        var go = GameObject.Find("FixedStation"); if (go == null) go = new GameObject("FixedStation");
        var r = go.GetComponent<SpriteRenderer>(); if (r == null) r = go.AddComponent<SpriteRenderer>();   // never ?? on a Unity object: a missing component is not C# null
        r.sprite = sprite; r.sortingLayerName = "FoodItems"; r.sortingOrder = -1;
        var width = (right - left) + 0.3f; var scale = width / sprite.bounds.size.x;          // hugs the machine and the cups with a little air
        go.transform.localScale = new Vector3(scale, scale * 0.62f, 1f);                       // the 0.62 squash is the 40-degree foreshortening of the board (sin 40)
        var h = sprite.bounds.size.y * scale * 0.62f;
        go.transform.position = new Vector3((left + right) / 2f, floorY + h / 2f, 0.06f);      // the tray's bottom edge on floorY; the objects' feet inside it
        // the station moves as one: the machine is the handle, the cups and the tray follow (owner, 16 October)
        var grp = go.GetComponent<StationGroup>(); if (grp == null) grp = go.AddComponent<StationGroup>();
        if (machine != null) grp.Bind(machine.transform, food != null ? food.transform : null, go.transform);
        else if (food != null) grp.Bind(food.transform, go.transform);                 // chapter 2: the ice cream station is its own handle
    }

    /// After the fixed food is placed, no other item may sit on it (owner, 18 October: the coconut tray overlapped the
    /// ice cream station). Every other live item whose circle (the drag system's own radius rule) touches a fixed item
    /// is moved to the nearest free spot on the table, searched on a grid from where it was.
    public static void PushOthersOff(TableLayer table, ServeableItem[] items)
    {
        if (table == null || items == null) return;
        var fixedFood = SessionManager.FixedFood.TryGetValue(SessionManager.CurrentChapter, out var f) ? f : null;
        if (string.IsNullOrEmpty(fixedFood)) return;
        var bounds = table.InteractiveBounds; if (bounds.size.x <= 0f) return;
        var live = new System.Collections.Generic.List<ServeableItem>();
        foreach (var it in items) if (it != null && it.gameObject.activeInHierarchy) live.Add(it);
        // fresh boxes first: this runs before the drag code measures the day's items, so a station that grew overnight
        // ("Two more flavours") was still measured at its old width and the food beside it stayed under it, red, Ready
        // grey (review P1, 7 December 2026; fixed 10 December)
        foreach (var it in live) { var dd = it.GetComponent<DraggableFood>(); if (dd != null) dd.RectBottom(); }
        var machine = fixedFood == "Coffee" ? Object.FindObjectOfType<CoffeeMachine>() : null;
        var fixedParts = new System.Collections.Generic.List<Component>();
        foreach (var it in live) if (it.GetFoodType() == fixedFood) fixedParts.Add(it);
        if (machine != null) fixedParts.Add(machine);
        var tray = GameObject.Find("FixedStation"); if (tray != null && tray.activeInHierarchy) fixedParts.Add(tray.transform);
        if (fixedParts.Count == 0) return;
        var stuck = false; var kept = SessionManager.Instance != null && SessionManager.Instance.HasSavedPositions() ? SessionManager.Instance.GetCurrentSession().savedFoodPositions : null;
        foreach (var it in live)
        {
            if (it.GetFoodType() == fixedFood) continue;
            // A food standing where the player put it, off the other foods and off the station, stays: the circle below is
            // wider than the drag's rule, so an apple basket set down under the coffee station (not red, Ready on) stood
            // somewhere else the next morning, and the bread and the cake with it (play test, 28 December 2026; live too)
            var own = it.GetComponent<DraggableFood>();
            if (own != null && kept != null && kept.Exists(p => p.foodType == it.GetFoodType()) && StandsWell(it, own, fixedParts, live)) continue;
            if (!Touches(it.transform, Radius(it), fixedParts, live, it)) continue;
            var start = it.transform.position; Vector3? best = null; var bestD = float.MaxValue;
            // A place where the food's rectangle hangs over the table's edge is no place: the clamp that follows
            // (KeepBoxesOnTable) slid the food back in, onto its neighbour, and nothing looked again. The Choux was
            // sent to the left edge every morning and slid back beside the Juice until the two touched: both red, Ready
            // grey, on chapter 2's first day (robot run, 18 December 2026). The second search below already had this test.
            var fit = it.GetComponent<DraggableFood>(); if (fit != null) fit.RectBottom();
            for (var y = bounds.min.y + 0.3f; y <= bounds.max.y - 0.3f; y += 0.25f)
                for (var x = bounds.min.x + 0.3f; x <= bounds.max.x - 0.3f; x += 0.25f)
                {
                    var p = new Vector3(x, y, start.z); var d = (p - start).sqrMagnitude; if (d >= bestD) continue;
                    if (fit != null)
                    {
                        var fc = new Vector2(x + fit.CentreOffset.x, y + fit.CentreOffset.y); var fh = fit.HalfSize;
                        if (fc.x - fh.x < bounds.min.x || fc.x + fh.x > bounds.max.x || fc.y - fh.y < bounds.min.y || fc.y + fh.y > bounds.max.y) continue;
                    }
                    it.transform.position = p;
                    if (!Touches(it.transform, Radius(it), fixedParts, live, it)) { best = p; bestD = d; }
                }
            var drag = it.GetComponent<DraggableFood>();
            // No place by the circle measure above (a big plate on a full table): the drag rule's own test, the same one
            // that greys Ready, finds the free places a player could drag it to. A Coconut bought in chapter 2 with seven
            // foods on stayed under the ice cream station and Ready stayed grey (play test, 30 November 2026; also live).
            if (best == null && drag != null)
            {
                drag.RectBottom();                                                     // a fresh measure of its rectangle
                var half = drag.HalfSize; var off = drag.CentreOffset;
                for (var y = bounds.min.y + 0.3f; y <= bounds.max.y - 0.3f; y += 0.25f)
                    for (var x = bounds.min.x + 0.3f; x <= bounds.max.x - 0.3f; x += 0.25f)
                    {
                        var p = new Vector3(x, y, start.z); var d = (p - start).sqrMagnitude; if (d >= bestD) continue;
                        var c = new Vector2(x + off.x, y + off.y);
                        if (c.x - half.x < bounds.min.x || c.x + half.x > bounds.max.x || c.y - half.y < bounds.min.y || c.y + half.y > bounds.max.y) continue;
                        it.transform.position = p;
                        // the box test itself: the drag code's HasOverlap has no list of foods yet at this point and
                        // passed every place (10 December 2026)
                        if (BoxClear(it, drag, fixedParts, live)) { best = p; bestD = d; }
                    }
            }
            var dest = best ?? start;
            if (drag != null) drag.SetRestPosition(dest); else it.transform.position = dest;
            if (best != null) Debug.Log($"FixedStation: moved {it.GetFoodType()} off the station to {best.Value}");
            else if (drag != null) { stuck = true; Debug.Log($"FixedStation: no free place for {it.GetFoodType()} at {start}"); }
        }
        if (stuck) Repack(bounds, fixedFood, fixedParts, live);
    }

    /// No free place for a food on the station (review P1, 7 December 2026: "Two more flavours" makes the station as wide
    /// as the table, and a full table had no gap left for the food it now covered): every movable food is placed again,
    /// the biggest first, each at the free place nearest its own. If even that leaves one without a place, all stay where
    /// they were (red, as before).
    static void Repack(Bounds bounds, string fixedFood, System.Collections.Generic.List<Component> fixedParts, System.Collections.Generic.List<ServeableItem> live)
    {
        var movable = new System.Collections.Generic.List<ServeableItem>();
        foreach (var it in live) if (it.GetFoodType() != fixedFood && it.GetComponent<DraggableFood>() != null) movable.Add(it);
        float Area(ServeableItem it) { var h = it.GetComponent<DraggableFood>().HalfSize; return h.x * h.y; }
        movable.Sort((a, b) => Area(b).CompareTo(Area(a)));
        var was = new System.Collections.Generic.Dictionary<ServeableItem, Vector3>();
        foreach (var it in movable) { was[it] = it.transform.position; it.transform.position += Vector3.up * 1000f; }   // off the table while the others are placed
        var placed = new System.Collections.Generic.Dictionary<ServeableItem, Vector3>();
        foreach (var it in movable)
        {
            var drag = it.GetComponent<DraggableFood>(); var start = was[it]; var half = drag.HalfSize; var off = drag.CentreOffset;
            Vector3? best = null; var bestD = float.MaxValue;
            for (var y = bounds.min.y + 0.3f; y <= bounds.max.y - 0.3f; y += 0.25f)
                for (var x = bounds.min.x + 0.3f; x <= bounds.max.x - 0.3f; x += 0.25f)
                {
                    var p = new Vector3(x, y, start.z); var d = (p - start).sqrMagnitude; if (d >= bestD) continue;
                    var c = new Vector2(x + off.x, y + off.y);
                    if (c.x - half.x < bounds.min.x || c.x + half.x > bounds.max.x || c.y - half.y < bounds.min.y || c.y + half.y > bounds.max.y) continue;
                    it.transform.position = p;
                    if (BoxClear(it, drag, fixedParts, live)) { best = p; bestD = d; }
                }
            if (best == null)
            {
                foreach (var m in movable) m.transform.position = was[m];
                Debug.Log($"FixedStation: no room for {it.GetFoodType()} even after re-placing the table; left as it was");
                return;
            }
            it.transform.position = best.Value; placed[it] = best.Value;
        }
        foreach (var kv in placed) kv.Key.GetComponent<DraggableFood>().SetRestPosition(kv.Value);
        Debug.Log($"FixedStation: re-placed {placed.Count} of {movable.Count} foods to clear the station");
    }

    static float Radius(Component c)
    {
        var d = c.GetComponent<DraggableFood>(); if (d != null && d.ItemRadius > 0f) return d.ItemRadius;
        var sr = c.GetComponent<SpriteRenderer>(); if (sr != null && sr.sprite != null) return Mathf.Max(sr.bounds.size.x, sr.bounds.size.y) / 2f;
        return 0.4f;
    }

    static bool Touches(Transform t, float r, System.Collections.Generic.List<Component> fixedParts, System.Collections.Generic.List<ServeableItem> live, ServeableItem self)
    {
        foreach (var p in fixedParts)
        {
            var sr = p.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null) { var b = sr.bounds; b.Expand(new Vector3(0.1f, 0.1f, 10f)); if (b.Contains(new Vector3(t.position.x, t.position.y, b.center.z)) || Circle(b, t.position, r)) return true; }
            else if (Vector2.Distance(p.transform.position, t.position) < r + 0.5f) return true;
        }
        foreach (var o in live)
            if (o != self && o.GetFoodType() != null && Overlaps(t, self, o)) return true;
        return false;
    }

    /// Two items' rectangles overlap (with 0.05 of room), the same test the arrangement's drag uses since 26 October 2026
    static bool Overlaps(Transform t, Component self, Component other)
    {
        Vector2 Half(Component c) { var d = c.GetComponent<DraggableFood>(); if (d != null) return d.HalfSize; var r = Radius(c); return new Vector2(r, r); }
        Vector2 Off(Component c) { var d = c.GetComponent<DraggableFood>(); return d != null ? d.CentreOffset : Vector2.zero; }
        var ha = Half(self); var hb = Half(other); var oa = Off(self); var ob = Off(other);
        var dx = Mathf.Abs(t.position.x + oa.x - (other.transform.position.x + ob.x)); var dy = Mathf.Abs(t.position.y + oa.y - (other.transform.position.y + ob.y));
        return dx < ha.x + hb.x + 0.05f && dy < ha.y + hb.y + 0.05f;
    }

    /// The drag rule's box test without the drag code's food list: clear of every other food's box, of the fixed parts
    /// that are not foods (the coffee machine) and of the table's pull handle.
    static bool BoxClear(ServeableItem self, DraggableFood drag, System.Collections.Generic.List<Component> fixedParts, System.Collections.Generic.List<ServeableItem> live)
    {
        foreach (var o in live) if (o != self && o.GetFoodType() != null && Overlaps(self.transform, self, o)) return false;
        var h = drag.HalfSize; var c = (Vector2)self.transform.position + drag.CentreOffset;
        foreach (var p in fixedParts)
        {
            if (p is ServeableItem) continue;
            var sr = p.GetComponent<SpriteRenderer>(); if (sr == null || sr.sprite == null) continue;
            var b = sr.bounds;
            if (Mathf.Abs(c.x - b.center.x) < h.x + b.extents.x && Mathf.Abs(c.y - b.center.y) < h.y + b.extents.y) return false;
        }
        return !PullHandle.TableOverlaps(c, h);
    }

    /// The player's own place is good: no other food's rectangle on it (the drag's own test, without the extra room), and
    /// not on the machine or its tray. Those two are pictures with an empty edge and the drag does not count them, so a
    /// food may come up to 0.2 into their frames; deeper it stands on the station and is moved off.
    static bool StandsWell(ServeableItem self, DraggableFood drag, System.Collections.Generic.List<Component> fixedParts, System.Collections.Generic.List<ServeableItem> live)
    {
        var h = drag.HalfSize; var c = (Vector2)self.transform.position + drag.CentreOffset;
        foreach (var o in live)
        {
            if (o == self) continue; var d = o.GetComponent<DraggableFood>(); if (d == null) continue;
            var at = (Vector2)o.transform.position + d.CentreOffset;
            if (Mathf.Abs(c.x - at.x) < h.x + d.HalfSize.x && Mathf.Abs(c.y - at.y) < h.y + d.HalfSize.y) return false;
        }
        const float edge = 0.2f;
        foreach (var p in fixedParts)
        {
            if (p is ServeableItem) continue;
            var sr = p.GetComponent<SpriteRenderer>(); if (sr == null || sr.sprite == null) continue;
            var b = sr.bounds;
            if (Mathf.Abs(c.x - b.center.x) < h.x + b.extents.x - edge && Mathf.Abs(c.y - b.center.y) < h.y + b.extents.y - edge) return false;
        }
        return !PullHandle.TableOverlaps(c, h);
    }

    static bool Circle(Bounds b, Vector3 c, float r)
    {
        var nx = Mathf.Clamp(c.x, b.min.x, b.max.x); var ny = Mathf.Clamp(c.y, b.min.y, b.max.y);
        return (nx - c.x) * (nx - c.x) + (ny - c.y) * (ny - c.y) < r * r;
    }
}
