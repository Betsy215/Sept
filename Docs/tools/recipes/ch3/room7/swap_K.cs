// chapter 3 room 7 preview (8 Dec 2026): the room picture and cloth design K (0 = the pink P5b), runtime only.
// run.sh replaces __K__; pictures in Store/cchapter_2026-12-08_room7
var R = "/Users/betzthebest/Desktop/Sept/Store/cchapter_2026-12-08_room7/";
System.Func<string, Sprite> L = p => { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(System.IO.File.ReadAllBytes(p)); t.wrapMode = TextureWrapMode.Clamp; return Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f); };
var canvas = GameObject.Find("Canvas"); var bg = canvas != null ? canvas.transform.Find("bg") : null; var img = bg != null ? bg.GetComponent<UnityEngine.UI.Image>() : null;
if (img == null) return "no bg";
if (img.sprite == null || img.sprite.texture.width != 1320) img.sprite = L(R + "room7_bg.png");
var cl = GameObject.Find("TableCloth"); var fr = GameObject.Find("ClothFront");
if (cl == null || fr == null) return "no cloth " + (cl == null) + (fr == null);
var cs = cl.GetComponent<SpriteRenderer>(); var fs = fr.GetComponent<SpriteRenderer>();
cs.sprite = L(R + "cloth/cloth___K__.png"); fs.sprite = L(R + "cloth/cloth_front___K__.png");
var cb = cl.transform.Find("ClothBack"); string bk = "noback";
if (cb != null) { var bs = cb.GetComponent<SpriteRenderer>(); var os = bs.sprite; var t2 = new Texture2D(2, 2, TextureFormat.RGBA32, false); t2.LoadImage(System.IO.File.ReadAllBytes(R + "cloth/cloth_back___K__.png")); t2.wrapMode = TextureWrapMode.Clamp;
  bs.sprite = Sprite.Create(t2, new Rect(0, 0, t2.width, t2.height), new Vector2(os.pivot.x / os.rect.width, os.pivot.y / os.rect.height), os.pixelsPerUnit * t2.width / os.rect.width); bk = "back ok"; }
var yoga = GameObject.Find("YogaHire"); if (yoga != null) yoga.SetActive(false);
return "cloth __K__ " + bk + " bg " + img.sprite.rect.size;
