var m = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (m == null) return "no map";
m.TapPlace(CH); return "tapped place CH";
