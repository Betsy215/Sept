// chapter 3 room 10b preview (9 Dec 2026): room picture __N__ of Store/cchapter_2026-12-09_room10 (g1 slate, g2 deeper blue), runtime only.
// run.sh replaces __N__; run after room7's swap_K.cs (cloth 0) and r7_shelf.cs.
var p = "/Users/betzthebest/Desktop/Sept/Store/cchapter_2026-12-09_room10/g__N___bg.png";
var canvas = GameObject.Find("Canvas"); var bg = canvas != null ? canvas.transform.Find("bg") : null; var img = bg != null ? bg.GetComponent<UnityEngine.UI.Image>() : null;
if (img == null) return "no bg";
var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(System.IO.File.ReadAllBytes(p)); t.wrapMode = TextureWrapMode.Clamp;
img.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f);
return "bg __N__ " + img.sprite.rect.size;
