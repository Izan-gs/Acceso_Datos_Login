using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    private PlayerInputsUI inputActions;
    [SerializeField] private CanvasGroup pauseMenuCanvasGroup; // UI panel that will get faded
    [SerializeField] private GameObject unsavedChangesPopUp; // Unsaved Changes PopUp
    [SerializeField] private Button applyChanges;
    [SerializeField] private Button applyDefault;
    [SerializeField] private float fadeDuration = 0.3f;

    private bool isPaused = false;
    private Coroutine fadeCoroutine; // To control and stop the animation if player presses fast


    private void Awake()
    {
        // Instantiate input map
        inputActions = new PlayerInputsUI();
    }

    private void OnEnable()
    {
        inputActions.Menu.Pause.performed += OnPausePressed;
        inputActions.Menu.Enable(); // Turning On all the input listeners

        applyChanges.onClick.AddListener(ApplyChanges); // Applying changes button click
        applyDefault.onClick.AddListener(ApplyDefault); // Applying default button click
    }

    private void OnDisable()
    {
        inputActions.Menu.Pause.performed -= OnPausePressed;
        inputActions.Menu.Disable(); // Turning Off all the input listeners

        applyChanges.onClick.RemoveListener(ApplyChanges);
        applyDefault.onClick.RemoveListener(ApplyDefault);
    }


    // Connects the input detection with the TogglePause logic
    private void OnPausePressed(InputAction.CallbackContext context)
    {
        TogglePause();
    }


    // Pauses and resumes the game, with a coroutine of fades
    private void TogglePause()
    {
        // Stop the animation if was executin one previously
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        if (!isPaused)
        {
            OpenMenu();
        }
        else
        {
            // Unsaved Changes Logic
            if (SaveSettingsManager.Instance != null && SaveSettingsManager.Instance.IsDirty)
            {
                unsavedChangesPopUp.SetActive(true); // If there are unsaved changes, we activate the popup
            }
            else
            {
                CloseMenu();
            }
        }
    }

    // Coroutine that manages alpha smoothly over time - Ensures that lerp is exactly 0
    private IEnumerator FadeCanvas(float startAlpha, float targetAlpha)
    {
        float startalpha = pauseMenuCanvasGroup.alpha;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            // CLUE: Using unscaledDeltaTime to ignore the pause timescale = 0;
            elapsedTime += Time.unscaledDeltaTime;

            // Calculating the progress percentage between 0 and 1
            float percentage = elapsedTime / fadeDuration;

            // Interpolating alpha linearly between start and target.
            pauseMenuCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, percentage);

            yield return null; // Waits next frame before continuing the loop
        }

        // We ensure to let Alpha exactly at the end of the loop
        pauseMenuCanvasGroup.alpha = targetAlpha;

        // Cleaning the reference to alert that there is no active animation
        fadeCoroutine = null;
    }

    // When clicked, Apply unsaved Changes
    private void ApplyChanges()
    {
        SaveSettingsManager.Instance.SaveSettings();
    }

    // Applies the default values on settings
    private void ApplyDefault()
    {
        SaveSettingsManager.Instance.ApplyDefaultValues();
    }

    // Enables and disables the "apply changes" button - FUTURE IMPORVEMENT
    //private  void UpdateApplyButtonState()
    //{
    //    if (SaveSettingsManager.Instance != null && applyChanges != null)
    //    {
    //        applyChanges.interactable = SaveSettingsManager.Instance.IsDirty;
    //    }
    //}

    // -------------------------------
    // Close / Open Menu
    // -------------------------------
    // Open Menu
    private void OpenMenu()
    {
        Time.timeScale = 0f; // Pausing the game

        // Enabling interaction before the fade ends
        pauseMenuCanvasGroup.interactable = true;
        pauseMenuCanvasGroup.blocksRaycasts = true; // Allows clicking buttons

        // Starting Fade In (0 to 1)
        fadeCoroutine = StartCoroutine(FadeCanvas(pauseMenuCanvasGroup.alpha, 1f));

        // Pausing
        isPaused = true;

        // Apply Changes Button state "disabled" - FUTURE IMPORVEMENT
        //UpdateApplyButtonState();
    }

    // Close menu
    private void CloseMenu()
    {
        Time.timeScale = 1f; // Resuming the game

        // Disabling interaction to avoid clicking invisible buttons
        pauseMenuCanvasGroup.interactable = false;
        pauseMenuCanvasGroup.blocksRaycasts = false; // Do not allow clicking buttons

        // Starting Fade Out (1 to 0)
        fadeCoroutine = StartCoroutine(FadeCanvas(pauseMenuCanvasGroup.alpha, 0f));

        // Pausing
        isPaused = false;
    }


    // -------------------------------
    // POP UP Interactions
    // -------------------------------
    public void ConfirmSaveAndExit()
    {
        if (SaveSettingsManager.Instance != null)
        {
            SaveSettingsManager.Instance.SaveSettings();
        }

        // Closing PopUp and closing menu
        unsavedChangesPopUp.SetActive(false);
        CloseMenu();
    }
    public void ConfirmDiscardAndExit()
    {
        if (SaveSettingsManager.Instance != null)
        {
            SaveSettingsManager.Instance.DiscardChanges();
        }

        // Closing PopUp and closing menu
        unsavedChangesPopUp.SetActive(false);
        CloseMenu();
    }
    public void ClosePopUpAndReturnToOptions()
    {
        // Simply closing the Pop Up
        unsavedChangesPopUp.SetActive(false);
    }
}
