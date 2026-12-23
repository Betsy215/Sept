using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Main-menu New game button. With no saved game it starts a new session on one tap. With one, it first asks
/// "Start a new game?" (owner, 5 December 2026: "change play to new game on menu, if they have a game already, when click
/// on new, show a pop up - start a new game?"; a returning player had lost five days to one tap; the older two-tap
/// notice was removed on 9 October). Use Continue to resume.
/// </summary>
public class ClickPlay : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Image _img;
    public Sprite _default, _pressed;
    public AudioClip _compressClip, _uncompressClip;
    public AudioSource _source;
    public string _sceneName;

    private bool launching;

    /// One guard for Play and Continue together (review R3, 26 November 2026): once either has been accepted the other
    /// ignores taps until the scene has changed, so Continue then Play inside the two-second wait cannot start a new
    /// session over the save. Static, so it is cleared when the main menu loads again (Awake) and if the wait is cut short.
    public static bool MenuLaunchAccepted;

    /// True when the finger was lifted over this button; a press that slides off is cancelled, like a normal button.
    public static bool ReleasedOver(Component button, PointerEventData eventData)
    {
        var rt = button.transform as RectTransform;
        if (rt == null || RectTransformUtility.RectangleContainsScreenPoint(rt, eventData.position, eventData.pressEventCamera)) return true;
        // The cookie sinks and shrinks while pressed (CookiePress), so a tap on its top edge is released just outside the
        // pressed picture: a finger that has not moved is still a tap (review, 29 November 2026).
        return (eventData.position - eventData.pressPosition).magnitude <= Mathf.Max(20f, 0.02f * Screen.height);
    }

    private void Awake()
    {
        MenuLaunchAccepted = false;
        // the cookie reads NEW GAME (was NEW); the scene still points at new.png, so it is swapped here
        var cookie = Resources.Load<Sprite>("UI/cookie_newgame");
        if (cookie != null) { _default = cookie; _pressed = cookie; if (_img != null) _img.sprite = cookie; }
    }

    /// A game worth keeping: the same rule that lights the Continue button.
    private static bool HasSavedGame()
    {
        var sm = SessionManager.Instance;
        if (sm == null || !sm.HasActiveSession()) return false;
        var s = sm.GetCurrentSession();
        return s != null && (s.tutorialSeen || s.levelsCompleted >= 1);
    }

    private void OnDisable()
    {
        if (launching) { launching = false; MenuLaunchAccepted = false; }   // the wait stops with the object: free the menu
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (launching || MenuLaunchAccepted) return;
        if (_img != null && _pressed != null) _img.sprite = _pressed;
        if (_source != null && _compressClip != null) _source.PlayOneShot(_compressClip);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (launching || MenuLaunchAccepted) return;
        if (_img != null && _default != null) _img.sprite = _default;
        if (_source != null && _uncompressClip != null) _source.PlayOneShot(_uncompressClip);

        if (!ReleasedOver(this, eventData)) return;   // slid off the button: no new game

        if (GameObject.Find("DailyTreatsCanvas") != null) return;   // the Daily Treats board is up: it comes first (its dim takes taps anyway)
        if (HasSavedGame()) { if (!NewGameConfirm.Showing) NewGameConfirm.Show(Launch); return; }   // ask first
        Launch();
    }

    private void Launch()
    {
        if (launching || MenuLaunchAccepted) return;
        launching = true;
        MenuLaunchAccepted = true;
        StartCoroutine(WaitForDelay(2));
    }

    private IEnumerator WaitForDelay(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);

        if (SessionManager.Instance == null)
        {
            var sessionManagerGO = new GameObject("SessionManager");
            sessionManagerGO.AddComponent<SessionManager>();
        }

        SessionManager.Instance.StartNewSession();

        if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();

        // A new game opens on the game map, the hand on chapter 1 (owner, 23 December 2026: "when a new game start, show game
        // map first, continue show game map too"); the tutorial (day 0) runs when the player opens day 1 (LevelManager,
        // TutorialDirector.IsDue), and ends on the map. It used to open straight in the tutorial.
        MapScreen.EnterChapter = false;
        SceneTransitionManager.Instance.TransitionToScene(_sceneName);
    }
}
