var parts = System.IO.File.ReadAllText("/tmp/ch3_off_ids.txt").Split('|'); var n = 0;
foreach (var p in parts) foreach (var s in p.Split(',')) { if (s.Length == 0) continue; var o = UnityEditor.EditorUtility.InstanceIDToObject(int.Parse(s));
  if (o is Renderer r) { r.enabled = true; n++; } else if (o is Behaviour b) { b.enabled = true; n++; } }
return "restored " + n;
