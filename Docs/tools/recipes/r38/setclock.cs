var p = Chapter3Proto.Instance; if (p == null) return "no chapter 3 screen";
var f = typeof(Chapter3Proto).GetField("clock", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); f.SetValue(p, TOf); return "clock " + f.GetValue(p);
