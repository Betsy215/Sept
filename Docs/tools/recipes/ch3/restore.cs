var parts = System.IO.File.ReadAllText("/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/cabin/lay/off_ids.txt").Split('|'); var n = 0;
foreach (var p in parts) foreach (var s in p.Split(',')) { if (s.Length == 0) continue; var o = UnityEditor.EditorUtility.InstanceIDToObject(int.Parse(s));
  if (o is Renderer r) { r.enabled = true; n++; } else if (o is Behaviour b) { b.enabled = true; n++; } }
return "restored " + n;
