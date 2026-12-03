// once per scene: the wall items at 0.85 of their table size (WallShelf.WallScale)
var decor = GameObject.Find("TableDecor"); var n = 0;
foreach (var name in new[] { "PotFlowers", "PotGreen" }) { var t = decor != null ? decor.transform.Find(name) : null; if (t != null) { t.localScale *= 0.85f; n++; } }
var jar = UnityEngine.Object.FindObjectOfType<CandyJar>(); if (jar != null) { jar.transform.localScale *= 0.85f; n++; }
var clock = UnityEngine.Object.FindObjectOfType<MoneyFlipClock>(); if (clock != null) { clock.transform.localScale *= 0.85f; n++; }
return "shrunk " + n;
