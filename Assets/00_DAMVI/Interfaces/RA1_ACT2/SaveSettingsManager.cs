using UnityEngine;

public class SaveSettingsManager : MonoBehaviour
{
    public static SaveSettingsManager Instance { get; private set; }

    public static System.Action OnSettingsDiscarded; // Event for discarded changes
    public static System.Action OnSettingsDefault; // Event for default changes
    public static System.Action<bool> OnDirtyStateChanged; // Event for dirty state changing

    // Has any changes?
    public bool IsDirty { get; private set; }

    // Keys for the PlayerPrefs
    // Audio
    private const string SFX_KEY = "SFXVolume";
    private const string MUSIC_KEY = "MusicVolume";
    // Resolution
    private const string FULLSCREEN_KEY = "Fullscreen";
    private const string WIDTH_KEY = "ResolutionWidth";
    private const string HEIGHT_KEY = "ResolutionHeight";

    // RAM Variables - Once loaded form disk, those represents the original values and we will work with those values
    // Audio
    public float SfxVolume { get; private set; }
    public float MusicVolume { get; private set; }
    // Resolution
    public bool IsFullScreen { get; private set; }
    public int ResolutionWidth { get; private set; }
    public int ResolutionHeight { get; private set; }

    // TEMP Variables - Those represent the changed values but not confirmed to be saved
    // Audio
    public float tempSfxVolume { get; private set; }
    public float tempMusicVolume { get; private set; }
    // Resolution
    public bool tempIsFullScreen { get; private set; }
    public int tempResolutionWidth { get; private set; }
    public int tempResolutionHeight { get; private set; }

    // DEFAULT Variables - Those are the default values
    // Audio
    private const float DEFAULT_SFX_VOLUME = 0.5f;
    private const float DEFAULT_MUSIC_VOLUME = 0.5f;
    // Resolution
    private const bool DEFAULT_FULLSCREEN = true;
    private const int DEFAULT_RESOLUTION_WIDTH = 1920;
    private const int DEFAULT_RESOLUTION_HEIGHT = 1080;




    // Creates GameObject and adds to Scene AUTOMATICALLY
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeAutomatic()
    {
        // Create empty container and adding the script
        GameObject container = new GameObject("Systems_SaveSettingsManager");
        container.AddComponent<SaveSettingsManager>();
        // Automatically detonates awake
    }

    // SINGLETON and Load
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load values from PlayerPrefs to RAM variables
            LoadSettings();
        }
        else if (Instance != null)
        {
            Destroy(gameObject); // Deletes duplicity
        }
    }


    // -------------------------------
    // Notifications from UI changes
    // -------------------------------
    // Audio
    public void hasSFXVolumeChanges(float value)
    {
        IsDirty = true; // There are changes

        tempSfxVolume = value; // saving into temp
    }
    public void hasMusicVolumeChanges(float value)
    {
        IsDirty = true; // There are changes

        tempMusicVolume = value; // saving into temp
    }
    // Resolution
    public void hasFullScreenChanges(bool value)
    {
        IsDirty = true; // There are changes

        tempIsFullScreen = value; // saving into temp
    }
    public void hasResolutionChanges(Resolution resolution)
    {
        IsDirty = true; // There are changes

        tempResolutionWidth = resolution.width; // saving into temp
        tempResolutionHeight = resolution.height; // saving into temp
    }


    // -------------------------------
    // Disk operations - Method PLAYERPREFS
    // -------------------------------
    // Save into disk
    public void SaveSettings()
    {
        if (IsDirty)
        {
            // RAM will take Temp values
            SyncronizeRamWithTemp();

            // Saves RAM into disk
            // Audio
            PlayerPrefs.SetFloat(SFX_KEY, SfxVolume);
            PlayerPrefs.SetFloat(MUSIC_KEY, MusicVolume);
            // Resolution
            PlayerPrefs.SetInt(FULLSCREEN_KEY, IsFullScreen ? 1 : 0);
            PlayerPrefs.SetInt(WIDTH_KEY, ResolutionWidth);
            PlayerPrefs.SetInt(HEIGHT_KEY, ResolutionHeight);
            PlayerPrefs.Save();

            // State to no changes
            IsDirty = false;

            // poner el botón de apply a desactivado y ponerlo activado en otra parte del script

        }
        // Avisar con un warning ?
    }
    // Load from disk - Or using default values
    private void LoadSettings()
    {
        // Audio
        MusicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        SfxVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        // Resolution
        IsFullScreen = PlayerPrefs.GetInt(FULLSCREEN_KEY, 1) == 1;
        ResolutionWidth = PlayerPrefs.GetInt(WIDTH_KEY, Screen.width);
        ResolutionHeight = PlayerPrefs.GetInt(HEIGHT_KEY, Screen.height);

        // Temp will take RAM values
        SyncronizeTempWithRam();

        // No changes
        IsDirty = false;
    }

    // -------------------------------
    // Discard Changes and Default Values
    // -------------------------------
    public void DiscardChanges()
    {
        // Temp will take RAM values, since they've been discarded
        SyncronizeTempWithRam();
        // Notice that changes have been discarded
        OnSettingsDiscarded?.Invoke();
        // State to no changes
        IsDirty = false;
    }
    public void ApplyDefaultValues()
    {
        // Override temp values
        // Audio
        tempSfxVolume = DEFAULT_SFX_VOLUME;
        tempMusicVolume = DEFAULT_MUSIC_VOLUME;
        // Resolution
        tempIsFullScreen = DEFAULT_FULLSCREEN;
        tempResolutionWidth = DEFAULT_RESOLUTION_WIDTH;
        tempResolutionHeight = DEFAULT_RESOLUTION_HEIGHT;

        // State changes true
        IsDirty = true;
        
        // Notice AudioManager with same event due to restore values connection event
        OnSettingsDefault?.Invoke();
    }

    // -------------------------------
    // Utilities
    // -------------------------------
    // Syncronizes Temp Variables with RAM ones
    private void SyncronizeTempWithRam()
    {
        // Audio
        tempSfxVolume = SfxVolume;
        tempMusicVolume = MusicVolume;
        // Resolution
        tempIsFullScreen = IsFullScreen;
        tempResolutionWidth = ResolutionWidth;
        tempResolutionHeight = ResolutionHeight;
    }
    // Syncronizes RAM Variables with Temmp ones
    private void SyncronizeRamWithTemp()
    {
        // Audio
        SfxVolume = tempSfxVolume;
        MusicVolume = tempMusicVolume;
        // Resolution
        IsFullScreen = tempIsFullScreen;
        ResolutionWidth = tempResolutionWidth;
        ResolutionHeight = tempResolutionHeight;
    }

}
