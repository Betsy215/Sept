var p = Chapter3Proto.Instance; if (p == null) return "no chapter 3 screen";
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var mth = typeof(Chapter3Proto).GetMethod("ArrangeDone", F); if (mth == null) return "no ArrangeDone";
mth.Invoke(p, null); return "kitchen Ready pressed";
