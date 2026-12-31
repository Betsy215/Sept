// play-mode screen at phone size (the window-less editor's is 640 x 480), so world-space pieces are placed for a phone
try { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(2064, 2752, "iPad 2064x2752"); } catch (System.Exception e) { return "set failed: " + e.Message; }
uint w, h; UnityEditor.PlayModeWindow.GetRenderingResolution(out w, out h);
return "play-mode resolution " + w + "x" + h + " | Screen now " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height;
