using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("AudioSources")]
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource musicSource;

    [Header("UI Sliders n Button")]
    [SerializeField] UnityEngine.UI.Button sfxButton;
    [SerializeField] Slider sfxSlider;
    [SerializeField] Slider musicSlider;

    [Header("Percentages")]
    [SerializeField] TextMeshProUGUI sfxPercentageText;
    [SerializeField] TextMeshProUGUI musicPercentageText;


    private void Start()
    {
        ApplyCurrentSettings();
    }

    private void OnEnable()
    {
        sfxButton.onClick.AddListener(PlaySFX); // Button sfx clicked
        sfxSlider.onValueChanged.AddListener(SetSFXVolume); // Slider changed
        musicSlider.onValueChanged.AddListener(SetMusicVolume); // Slider changed

        SaveSettingsManager.OnSettingsDiscarded += RestoreValues; // Listener to discarded changes from manager
        SaveSettingsManager.OnSettingsDefault += DefaultValues; // Listener to default changes from manager
    }

    private void OnDisable()
    {
        sfxButton.onClick.RemoveListener(PlaySFX);
        sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
        musicSlider.onValueChanged.RemoveListener(SetMusicVolume);

        SaveSettingsManager.OnSettingsDiscarded -= RestoreValues;
        SaveSettingsManager.OnSettingsDefault -= DefaultValues;
    }


    // Playing the sound
    public void PlaySFX()
    {
        sfxSource.Play();
    }

    public void SetSFXVolume(float value)
    {
        // Changing the value on source
        ApplyOnSource(sfxSource, value);

        // Notify SaveSettingsManager
        SaveSettingsManager.Instance.hasSFXVolumeChanges(value);

        // Updating percentage
        UpdatePercentage(value, sfxPercentageText);
    }
    public void SetMusicVolume(float value)
    {
        // Changing the value on source
        ApplyOnSource(musicSource, value);

        // Notify SaveSettingsManager
        SaveSettingsManager.Instance.hasMusicVolumeChanges(value);

        // Updating percentage
        UpdatePercentage(value, musicPercentageText);
    }


    // Apply value on source
    private void ApplyOnSource(AudioSource source, float volume)
    {
        source.volume = volume;
    }

    // Updates the percentage of the sliders visually
    private void UpdatePercentage(float value, TextMeshProUGUI textPlace)
    {
        int percentage = Mathf.RoundToInt(value * 100f);
        textPlace.SetText("{0}%", percentage);
        Debug.Log("ALGO:");
    }

    // Applies the RAM values and sets sources, visuals and values - Called at the Start and Discard event
    private void ApplyCurrentSettings()
    {
        // Load RAM values from SaveSettingsManager
        float sfxVolume = SaveSettingsManager.Instance.SfxVolume;
        float musicVolume = SaveSettingsManager.Instance.MusicVolume;

        // WITHOUT NOTIFY

        // Initiate values on SLIDERS - or same - Restores values on SLIDERS
        sfxSlider.SetValueWithoutNotify(sfxVolume);
        musicSlider.SetValueWithoutNotify(musicVolume);

        // Apply initial volume values on SOURCES - or same - Restores volume values on SOURCES
        ApplyOnSource(sfxSource, sfxVolume);
        ApplyOnSource(musicSource, musicVolume);

        // Update percentages
        UpdatePercentage(sfxVolume, sfxPercentageText);
        UpdatePercentage(musicVolume, musicPercentageText);
    }




    // Restores the UI values in case that decides not to save changes - called from SaveSettingsManager
    public void RestoreValues()
    {
        ApplyCurrentSettings();
    }

    // Restores the UI values to default
    public void DefaultValues()
    {
        // Load Temp values from SaveSettingsManager
        float tempSfxVolume = SaveSettingsManager.Instance.tempSfxVolume;
        float tempMusicVolume = SaveSettingsManager.Instance.tempMusicVolume;

        // WITHOUT NOTIFY

        // Restores values on SLIDERS
        sfxSlider.SetValueWithoutNotify(tempSfxVolume);
        musicSlider.SetValueWithoutNotify(tempMusicVolume);

        // Restores volume values on SOURCES
        ApplyOnSource(sfxSource, tempSfxVolume);
        ApplyOnSource(musicSource, tempMusicVolume);

        // Percentage updating
        UpdatePercentage(tempSfxVolume, sfxPercentageText);
        UpdatePercentage(tempMusicVolume, musicPercentageText);
    }
}
