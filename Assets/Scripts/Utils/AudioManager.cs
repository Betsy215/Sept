using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")] public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Background Music")] public AudioClip mainMenuMusic;
    public AudioClip arrangementPhaseMusic; // NEW: Music for arrangement phase
    public AudioClip[] gameplayPlaylist = new AudioClip[2]; // the two day tracks of the scene; the whole day list is DayTracks
    public AudioClip levelCompleteMusic;
    public AudioClip shopMusic;

    [Header("Sound Effects")] public AudioClip buttonClickSFX;
    public AudioClip orderCompleteSFX;
    public AudioClip itemPickupSFX;
    public AudioClip levelWinSFX;
    public AudioClip wrongItemSFX;
    public AudioClip customerWalkInSFX;

    [Header("Order Complete Sounds - Defaults")]
    public AudioClip defaultPerfectOrderSound;

    public AudioClip defaultOrderDoneSound;

    [Header("Audio Settings")] [Range(0f, 1f)]
    public float musicVolume = 0.7f;

    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    [Header("Auto-Start Settings")] public bool autoStartMainMenuMusic = true;
    [Tooltip("Main-menu music starts automatically whenever this scene is loaded.")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Money/Counting Sounds")] public AudioClip moneyCountSound;
    public AudioClip moneyCompleteSound;

    // Audio enable/disable states
    private bool musicEnabled = true;
    private bool sfxEnabled = true;

    // NEW: Playlist variables
    private bool isPlaylistActive = false;
    private Coroutine playlistCoroutine;
    private string currentMusicType = "";

    private void Awake()
    {
        Debug.Log("AudioManager: Awake called!");

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioManager();
        }
        else
        {
            Debug.Log("AudioManager: Destroying duplicate instance");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (Instance != this) return;

        // Start is only called once on the persistent instance, so scene-driven music
        // (main menu) is handled through sceneLoaded instead.
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        // every screen needs one listener: the Map scene was made without one, so nothing on it was ever heard, not the
        // unlock's fanfare, not the chimes, not the music (owner, 25 December 2026: "I still don't hear any sound effect when
        // a chapter is unlocked ... Maybe that scene doesn't have sound wired up")
        if (FindObjectOfType<AudioListener>() == null)
        {
            var cam = Camera.main != null ? Camera.main.gameObject : null;
            (cam != null ? cam : new GameObject("Listener")).AddComponent<AudioListener>();
        }
        if (autoStartMainMenuMusic && scene.name == mainMenuSceneName) PlayMainMenuMusic();
    }

    /// The whole game's loudness, music and every sound together (owner, 9 December 2026: "adjust the volume of the game
    /// including everything to be slightly lower", it was too loud beside a podcast). 1 = as loud as before. Ads play
    /// their own sound outside the game and are not changed by this.
    public const float MasterVolume = 0.6f;

    private void InitializeAudioManager()
    {
        Debug.Log("AudioManager: Initializing...");
        AudioListener.volume = MasterVolume;

        if (musicSource == null)
        {
            Debug.Log("AudioManager: Creating Music Source");
            var musicGO = new GameObject("Music Source");
            musicGO.transform.SetParent(transform);
            musicSource = musicGO.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = musicVolume;
        }

        if (sfxSource == null)
        {
            Debug.Log("AudioManager: Creating SFX Source");
            var sfxGO = new GameObject("SFX Source");
            sfxGO.transform.SetParent(transform);
            sfxSource = sfxGO.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
        }

        Debug.Log("AudioManager: Initialization complete!");
    }

    // Core music methods
    public void PlayMusic(AudioClip musicClip, bool shouldLoop = true)
    {
        if (musicClip == null || musicSource == null || !musicEnabled)
        {
            Debug.Log(
                $"AudioManager: Cannot play music. Clip: {musicClip != null}, Source: {musicSource != null}, Enabled: {musicEnabled}");
            return;
        }

        Debug.Log($"AudioManager: Playing music: {musicClip.name} (Loop: {shouldLoop})");
        musicSource.clip = musicClip;
        musicSource.loop = shouldLoop;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip sfxClip)
    {
        if (sfxClip == null || sfxSource == null || !sfxEnabled)
        {
            Debug.Log(
                $"AudioManager: Cannot play SFX. Clip: {sfxClip != null}, Source: {sfxSource != null}, Enabled: {sfxEnabled}");
            return;
        }

        Debug.Log($"AudioManager: Playing SFX: {sfxClip.name}");
        sfxSource.PlayOneShot(sfxClip);
    }

    /// The same, softer (0 to 1): a clip that was made louder than the others
    public void PlaySFX(AudioClip sfxClip, float volume)
    {
        if (sfxClip == null || sfxSource == null || !sfxEnabled) return;
        Debug.Log($"AudioManager: Playing SFX: {sfxClip.name}");
        sfxSource.PlayOneShot(sfxClip, volume);
    }

    // NEW: Arrangement phase music
    public void PlayArrangementMusic()
    {
        if (arrangementPhaseMusic != null)
        {
            StopPlaylist();
            currentMusicType = "arrangement";
            PlayMusic(arrangementPhaseMusic, true);
            Debug.Log("AudioManager: Playing arrangement phase music");
        }
        else
        {
            Debug.LogWarning("AudioManager: No arrangement phase music assigned!");
            // Fallback to main menu music if arrangement music not assigned
            PlayMainMenuMusic();
        }
    }

    public void PlayCustomerWalkIn()
    {
        PlaySFX(customerWalkInSFX);
    }

    // The day's music since 27 December 2026 (owner: "during a gameplay we would keep two of the exisitng ones and inlcude
    // all the new ones, i want them to be a list, we play one each day then again, loop the entire playlist so each day has
    // different musich"; the bird cut left the list, the birds of the table-setting stay). One track a day, looping; the
    // next day takes the next one, round and round, kept between launches. "#n" = gameplayPlaylist[n] (the scene's two:
    // Cute music, Piano country music); a name = Resources/Music/<name> (the owner's five picks: on this Mac only, not in
    // the public repository, Docs/tools/music_check.sh). A track that is missing is skipped. Before: the scene's three
    // back to back from a random one, inside each day.
    public static readonly string[] DayTracks = { "#0", "happy_go_whistle", "ukulele_of_siesta", "#1", "whistle_ukulele", "tropical_marimba", "sundays_great_adventure" };
    public const string DayTrackKey = "ftc.music.daytrack";   // PlayerPrefs: the place in DayTracks of the next day's track
    private AudioClip dayTrack; private int dayTrackOwner;     // the running day's track, and the day (its LevelManager) it was picked for
    private AudioClip DayTrackAt(int i)
    {
        var t = DayTracks[i];
        if (t[0] != '#') return Resources.Load<AudioClip>("Music/" + t);
        var n = t[1] - '0'; return gameplayPlaylist != null && n < gameplayPlaylist.Length ? gameplayPlaylist[n] : null;
    }
    /// Picked once a day: a pause, the music switch and the kitchen keep the day's track; a day started again takes the next.
    private AudioClip DayTrack()
    {
        var level = FindObjectOfType<LevelManager>(); var owner = level != null ? level.GetInstanceID() : 0;
        if (dayTrack != null && owner == dayTrackOwner) return dayTrack;
        var n = DayTracks.Length; var at = Mathf.Abs(PlayerPrefs.GetInt(DayTrackKey, 0)) % n;
        for (var k = 0; k < n; k++)
        {
            var i = (at + k) % n; var clip = DayTrackAt(i);
            if (clip == null) continue;
            PlayerPrefs.SetInt(DayTrackKey, (i + 1) % n); dayTrack = clip; dayTrackOwner = owner; return clip;
        }
        return null;
    }

    public void PlayGameplayPlaylist()
    {
        var clip = DayTrack();
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: no day track found! Using fallback music.");
            if (mainMenuMusic != null) PlayMainMenuMusic();
            return;
        }

        StopPlaylist();
        currentMusicType = "gameplay";
        PlayMusic(clip, true);
    }

    public void StopPlaylist()
    {
        if (isPlaylistActive)
        {
            isPlaylistActive = false;
            if (playlistCoroutine != null)
            {
                StopCoroutine(playlistCoroutine);
                playlistCoroutine = null;
            }

            Debug.Log("AudioManager: Playlist stopped");
        }
    }

    public void StopMusic()
    {
        StopPlaylist();
        if (musicSource != null)
        {
            musicSource.Stop();
            Debug.Log("AudioManager: Music stopped");
        }

        currentMusicType = "";
    }

    // Convenience music methods
    public void PlayMainMenuMusic()
    {
        StopPlaylist();
        currentMusicType = "mainmenu";
        PlayMusic(mainMenuMusic, true);
    }

    public void PlayGameplayMusic()
    {
        PlayGameplayPlaylist();
    }

    public void PlayShopMusic()
    {
        StopPlaylist();
        currentMusicType = "shop";
        PlayMusic(shopMusic, true);
    }

    public void PlayLevelCompleteMusic()
    {
        StopPlaylist();
        currentMusicType = "levelcomplete";
        PlayMusic(levelCompleteMusic, false);
    }

    // SFX convenience methods
    public void PlayButtonClick()
    {
        if (Time.unscaledTime - CookiePress.LastCrunchAt < 0.5f) return;   // a cookie button already crunched for this tap
        PlaySFX(buttonClickSFX);
    }

    public void PlayOrderComplete()
    {
        if (orderCompleteSFX == null || sfxSource == null || !sfxEnabled) return;
        sfxSource.PlayOneShot(orderCompleteSFX, sfxVolume * 0.7f);
    }

    public void PlayPurchaseSound()
    {
        PlaySFX(orderCompleteSFX);
    }

    public void PlayItemPickup()
    {
        PlaySFX(itemPickupSFX);
    }

    public void PlayLevelWin()
    {
        PlaySFX(levelWinSFX);
    }

    public void PlayWrongItemSFX()
    {
        PlaySFX(wrongItemSFX);
    }

    public void PlayMoneyCount()
    {
        PlaySFX(moneyCountSound);
    }

    public void PlayMoneyTransferComplete()
    {
        PlaySFX(moneyCompleteSound);
    }

    // Settings methods
    public void SetMusicEnabled(bool enabled)
    {
        // Settings re-apply on every scene load; ignore no-op calls so the current track is not restarted.
        if (enabled == musicEnabled) return;

        musicEnabled = enabled;
        Debug.Log($"AudioManager: Music {(enabled ? "enabled" : "disabled")}");

        if (!enabled)
        {
            // Stop playback but keep currentMusicType so re-enabling resumes the right music.
            StopPlaylist();
            if (musicSource != null) musicSource.Stop();
        }
        else
            // Resume appropriate music based on what was playing
            switch (currentMusicType)
            {
                case "gameplay":
                    PlayGameplayPlaylist();
                    break;
                case "arrangement":
                    PlayArrangementMusic();
                    break;
                case "mainmenu":
                    PlayMainMenuMusic();
                    break;
                case "shop":
                    PlayShopMusic();
                    break;
                case "levelcomplete":
                    PlayLevelCompleteMusic();
                    break;
                default:
                    if (musicSource != null && musicSource.clip != null && !TutorialDirector.DemoRunning)   // music switched back on inside a tutorial: it stays silent (9 December 2026)
                    {
                        musicSource.Play();
                        Debug.Log($"AudioManager: Resumed music - {musicSource.clip.name}");
                    }

                    break;
            }
    }

    public void SetSFXEnabled(bool enabled)
    {
        sfxEnabled = enabled;
    }

    public bool IsSFXEnabled()
    {
        return sfxEnabled;
    }
}