using UnityEngine;
using UnityEngine.UI;

public class UnsavedChangesPopUp : MonoBehaviour
{

    [SerializeField] private PauseMenu pauseMenuController;

    [Header("UI Buttons")]
    [SerializeField] private Button saveButton;
    [SerializeField] private Button discardButton;
    [SerializeField] private Button cancelButton;


    private void OnEnable()
    {
        saveButton.onClick.RemoveAllListeners();
        discardButton.onClick.RemoveAllListeners();
        cancelButton.onClick.RemoveAllListeners();

        saveButton.onClick.AddListener(OnSaveClicked);
        discardButton.onClick.AddListener(OnDiscardClicked);
        cancelButton.onClick.AddListener(OnCancelClicked);
    }

    private void OnDisable()
    {
        saveButton.onClick.RemoveListener(OnSaveClicked);
        discardButton.onClick.RemoveListener(OnDiscardClicked);
        cancelButton.onClick.RemoveListener(OnCancelClicked);
    }


    private void OnSaveClicked()
    {
        pauseMenuController.ConfirmSaveAndExit();
    }

    private void OnDiscardClicked()
    {
        pauseMenuController.ConfirmDiscardAndExit();
    }

    private void OnCancelClicked()
    {
        pauseMenuController.ClosePopUpAndReturnToOptions();
    }

}
