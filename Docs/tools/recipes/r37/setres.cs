// play-mode screen at phone size (the window-less editor's is 640 x 480), so world-space pieces are placed for a phone
try { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1320, 2868, "Phone 1320x2868"); } catch (System.Exception e) { return "set failed: " + e.Message; }
uint w, h; UnityEditor.PlayModeWindow.GetRenderingResolution(out w, out h);
return "play-mode resolution " + w + "x" + h + " | Screen now " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height;
