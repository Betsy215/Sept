// an older save whose last day was a chapter 2 day: one list, no chapter
var s = SessionManager.Instance.GetCurrentSession(); s.foodPlacesChapter = 0; s.otherTables = null; s.savedFoodPositions.Clear();
System.Action<string, float, float> add = (f, x, y) => s.savedFoodPositions.Add(new SessionData.FoodItemPosition(f, new UnityEngine.Vector3(x, y, 0f)));
add("Choux", -1.21f, -0.88f); add("Cake", 1.55f, -1.99f); add("Juice", 0.02f, -1.98f); add("Coconut", 0.30f, -0.99f); add("IceCream", -0.14f, -3.35f); add("Cookies", -1.45f, -1.99f); return "legacy";
