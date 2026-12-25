var p = Chapter3Proto.Instance; var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public;
var m = typeof(Chapter3Proto).GetMethod("METHOD", F); if (m == null) return "no method"; m.Invoke(p, new object[] { ARGS }); return "METHOD ARGS";
