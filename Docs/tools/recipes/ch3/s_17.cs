
System.Func<string, Sprite> L = p => { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(System.IO.File.ReadAllBytes(p)); t.wrapMode = TextureWrapMode.Clamp; return Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f); };
var canvas = GameObject.Find("Canvas"); var bg = canvas != null ? canvas.transform.Find("bg") : null; var img = bg != null ? bg.GetComponent<UnityEngine.UI.Image>() : null;
if (img == null) return "no bg";
var old = img.sprite; img.sprite = L("/Users/betzthebest/Desktop/Sept/Store/cchapter_2026-12-01_cabin/c3b/C3a_s17.png");
var cl = GameObject.Find("TableCloth"); var fr = GameObject.Find("ClothFront");
if (cl == null || fr == null) return "no cloth " + (cl == null) + (fr == null);
var cs = cl.GetComponent<SpriteRenderer>(); var fs = fr.GetComponent<SpriteRenderer>();
var o1 = cs.sprite.bounds.size; cs.sprite = L("/Users/betzthebest/Desktop/Sept/Store/cchapter_2026-12-01_cabin/cloth_pinks/cloth_B.png"); fs.sprite = L("/Users/betzthebest/Desktop/Sept/Store/cchapter_2026-12-01_cabin/cloth_pinks/cloth_front_B.png");
var cb = cl.transform.Find("ClothBack"); string bk = "noback";
if (cb != null) { var bs = cb.GetComponent<SpriteRenderer>(); var os = bs.sprite; var t2 = new Texture2D(2, 2, TextureFormat.RGBA32, false); t2.LoadImage(System.IO.File.ReadAllBytes("/Users/betzthebest/Desktop/Sept/Store/cchapter_2026-12-01_cabin/cloth_pinks/cloth_back_B.png")); t2.wrapMode = TextureWrapMode.Clamp;
  bs.sprite = Sprite.Create(t2, new Rect(0, 0, t2.width, t2.height), new Vector2(os.pivot.x / os.rect.width, os.pivot.y / os.rect.height), os.pixelsPerUnit * t2.width / os.rect.width); bk = "back " + os.rect.size + " ppu " + os.pixelsPerUnit; }
var yoga = GameObject.Find("YogaHire"); if (yoga != null) yoga.SetActive(false);
return bk + "; yoga hidden " + (yoga != null) + "; bg " + (old != null ? old.name + " " + old.rect.size : "-") + " cloth " + o1 + " -> " + cs.sprite.bounds.size + " front " + fs.sprite.bounds.size;
