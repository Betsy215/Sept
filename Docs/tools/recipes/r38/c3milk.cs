var p = Chapter3Proto.Instance; var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var T = typeof(Chapter3Proto); int seat = WHO;
var g = seat < 0 ? T.GetField("standing", F).GetValue(p) : (T.GetField("seats", F).GetValue(p) as System.Array).GetValue(seat); if (g == null) return "nobody";
int kind = -1; foreach (var i in (System.Collections.IEnumerable)g.GetType().GetField("order").GetValue(g)) { var it = i.GetType(); if (!(bool)it.GetField("served").GetValue(i)) { kind = (int)it.GetField("kind").GetValue(i); break; } }
if (kind == 1 && !(bool)T.GetField("milkHeld", F).GetValue(p)) p.TapDrink(1);
var mf = T.GetField("mugFull", F).GetValue(p) as bool[]; if (kind == 2 && !mf[0]) { p.TapCocoa(-1); return "cocoa being made"; }
T.GetMethod("TapBubble", F).Invoke(p, new object[] { g }); return "drink " + kind + " to " + seat;
