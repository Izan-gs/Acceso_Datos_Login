using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResolutionManager : MonoBehaviour
{
    [Header("References Elements")]
    [SerializeField] Toggle fullScreenToggle;
    [SerializeField] TMP_Dropdown resolutionDropDown;

    [Header("UI Text References")]
    [SerializeField] private TextMeshProUGUI fullScreenText;
    [SerializeField] private TextMeshProUGUI windowedText;

    [Header("Fullscreen Active Text Color UI")]
    [SerializeField] private Color activeColor = new Color(0.21f, 1f, 0f); // Green
    [SerializeField] private Color inactiveColor = new Color(0.9f, 0.9f, 0.9f); // Gray

    // Local variable
    private List<Resolution> uniqueResolutions = new(); // Avoids duplications by widht and height, ignoring refresh rate


    void Start()
    {
        // Build the unique resolutions
        BuildUniqueResolutions();

        ApplyCurrentSettings();
    }

    private void OnEnable()
    {
        fullScreenToggle.onValueChanged.AddListener(OnFullScreenToggleChanged); // Toggle changed
        resolutionDropDown.onValueChanged.AddListener(OnResolutionChanged); // Resolution changed

        SaveSettingsManager.OnSettingsDiscarded += RestoreValues; // Listener to discarded changes from manager
        SaveSettingsManager.OnSettingsDefault += DefaultValues; // Listener to default changes from manager
    }

    private void OnDisable()
    {
        fullScreenToggle.onValueChanged.RemoveListener(OnFullScreenToggleChanged);
        resolutionDropDown.onValueChanged.RemoveListener(OnResolutionChanged);

        SaveSettingsManager.OnSettingsDiscarded -= RestoreValues;
        SaveSettingsManager.OnSettingsDefault -= DefaultValues;
    }

    
    void OnFullScreenToggleChanged(bool value)
    {
        // Changing the value on source - Screen
        ApplyFullScreen(value);

        // Notify SaveSettingsManager
        SaveSettingsManager.Instance.hasFullScreenChanges(value);

        // Visual Update
        UpdateTextColors(value);
    }

    private void OnResolutionChanged(int index)
    {
        Resolution resolution = uniqueResolutions[index]; // DropDown contains the same index as uniqueResolutions
        bool isFullScreen = SaveSettingsManager.Instance.IsFullScreen; // Getting the Toggle value from SaveSettings

        // Changing the value on source - Screen
        ApplyResolution(resolution, isFullScreen);

        // Notify SaveSettingsManager
        SaveSettingsManager.Instance.hasResolutionChanges(resolution);
    }

    // Apply the chosen dimensions by resolution parameter
    private void ApplyResolution(Resolution resolution, bool isFullScreen)
    {
        Screen.SetResolution(
            resolution.width,
            resolution.height,
            Screen.fullScreen = isFullScreen // Stablish the Toggle value instead of fullScreenMode
        );
    }

    // Applying the fullscreen by bool 1 and windowed by bool 0
    private void ApplyFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }

    // Updates the visual Fullscreen UI text colors
    private void UpdateTextColors(bool isFullScreen)
    {
        if (isFullScreen)
        {
            // If fullscreen, text goes green and windowed gray.
            fullScreenText.color = activeColor;
            windowedText.color = inactiveColor;
        }
        else
        {
            // If not fullscreen, text goes gray and windowed green.
            fullScreenText.color = inactiveColor;
            windowedText.color = activeColor;
        }
    }

    // Obtain unique resolution options by removing duplicates based on width and height
    private void BuildUniqueResolutions()
    {
        HashSet<string> seen = new(); // Saves the unique resolutions
        List<string> options = new(); // Contains the text that will be shown on dropdown

        foreach (Resolution resolution in Screen.resolutions)
        {
            string key = $"{resolution.width}x{resolution.height}";

            if (seen.Add(key))
            {
                uniqueResolutions.Add(resolution);
                options.Add($"{resolution.width} x {resolution.height}");
            }
        }

        // Populate the Dropdown.
        resolutionDropDown.ClearOptions();
        resolutionDropDown.AddOptions(options);
    }

    // Finds index on uniqueResolution
    private int FindResolutionIndex(int width, int height)
    {
        int index = -1;

        for (int i = 0; i < uniqueResolutions.Count && index == -1; i++)
        {
            if (uniqueResolutions[i].width == width &&
                uniqueResolutions[i].height == height)
            {
                index = i;
            }
        }

        return index;
    }

    // Applies the RAM values and sets sources, visuals and values - Called at the Start and Discard event
    private void ApplyCurrentSettings()
    {
        // Load RAM values from SaveSettingsManager
        bool isFullScreen = SaveSettingsManager.Instance.IsFullScreen;
        Resolution resolution = new Resolution
        {
            width = SaveSettingsManager.Instance.ResolutionWidth,
            height = SaveSettingsManager.Instance.ResolutionHeight
        };

        // WITHOUT NOTIFY

        // Initiate value - or same - Restores values
        // Toggle
        fullScreenToggle.SetIsOnWithoutNotify(isFullScreen);
        // DropDown
        int index = FindResolutionIndex(resolution.width, resolution.height); // We search for the index that contains our saved resolution
        if (resolutionDropDown.options.Count > 0 && index != -1) // If there are options and index is valid
        {
            resolutionDropDown.SetValueWithoutNotify(index);
            resolutionDropDown.RefreshShownValue();
        }

        // Apply initial value to the Screen - or same - Restore values
        ApplyFullScreen(isFullScreen);
        ApplyResolution(resolution, isFullScreen);

        // Updating text color
        UpdateTextColors(isFullScreen);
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
        bool tempIsFullScreen = SaveSettingsManager.Instance.tempIsFullScreen;
        Resolution resolution = new Resolution
        {
            width = SaveSettingsManager.Instance.tempResolutionWidth,
            height = SaveSettingsManager.Instance.tempResolutionHeight
        };

        // WITHOUT NOTIFY

        // Initiate value - or same - Restores values
        // Toggle
        fullScreenToggle.SetIsOnWithoutNotify(tempIsFullScreen);
        // DropDown
        int index = FindResolutionIndex(resolution.width, resolution.height); // We search for the index that contains our saved resolution
        if (resolutionDropDown.options.Count > 0 && index != -1) // If there are options and index is valid
        {
            resolutionDropDown.SetValueWithoutNotify(index);
            resolutionDropDown.RefreshShownValue();
        }

        // Apply initial value to the Screen - or same - Restore values
        ApplyFullScreen(tempIsFullScreen);
        ApplyResolution(resolution, tempIsFullScreen);

        // Updating text color
        UpdateTextColors(tempIsFullScreen);
    }
}
