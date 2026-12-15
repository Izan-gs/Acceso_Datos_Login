using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// BUG - Revisar antes de implementar
/// </summary>
public class SelectionControllerImproved : MonoBehaviour
{
    [Header("Selection")]
    [SerializeField] private GameObject firstSelectedButton;

    private GameObject lastSelectedButton;
    private Button[] everyButton;




    private void Awake()
    {
        RefreshButtonList();
    }

    private void Start()
    {
        RestoreSelection();
    }

    private void LateUpdate()
    {
        if (EventSystem.current != null)
        {
            GameObject current =
                EventSystem.current.currentSelectedGameObject;

            if (IsGameObjectValid(current))
            {
                lastSelectedButton = current;
            }
            else
            {
                RestoreSelection();
            }
        }
    }

    // ---------------------------------------------------------
    // SELECTION
    // ---------------------------------------------------------

    #region Selection

    public void UpdateSelection(GameObject selectedButton)
    {
        if (IsGameObjectValid(selectedButton))
        {
            if (EventSystem.current != null)
            {
                lastSelectedButton = selectedButton;

                EventSystem.current.SetSelectedGameObject(
                    selectedButton
                );
            }
        }
    }

    public void SetFirstSelectedButton(GameObject newFirstButton)
    {
        firstSelectedButton = newFirstButton;
        UpdateSelection(firstSelectedButton);
    }

    private void RestoreSelection()
    {
        if (IsGameObjectValid(lastSelectedButton))
        {
            UpdateSelection(lastSelectedButton);
        }
        else if (IsGameObjectValid(firstSelectedButton))
        {
            UpdateSelection(firstSelectedButton);
        }
        else
        {
            bool buttonFound = false;

            foreach (Button button in everyButton)
            {
                if (!buttonFound && IsButtonComponentValid(button))
                {
                    UpdateSelection(button.gameObject);
                    buttonFound = true;
                }
            }
        }
    }

    #endregion

    // ---------------------------------------------------------
    // BUTTON MANAGEMENT
    // ---------------------------------------------------------

    #region Button Management

    public void RefreshButtonList()
    {
        everyButton = Object.FindObjectsByType<Button>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );
    }

    private bool IsButtonComponentValid(Button button)
    {
        bool valid = false;

        if (button != null &&
            button.interactable &&
            button.gameObject.activeInHierarchy)
        {
            valid = true;
        }

        return valid;
    }

    private bool IsGameObjectValid(GameObject target)
    {
        bool valid = false;

        if (target != null)
        {
            Button button = target.GetComponent<Button>();

            valid = IsButtonComponentValid(button);
        }

        return valid;
    }

    #endregion
}
