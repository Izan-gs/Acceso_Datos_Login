using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class SelectionController : MonoBehaviour
{
    // First button
    [SerializeField] private GameObject firstSelectedButton;
    // Saves the last valid selected button
    private GameObject lastSelectedButton;
    // Buttons in the scene
    private Button[] everyButton;

    void Start()
    {
        // 1. At the beginning, we set the initial button as the last selected button by default
        if (firstSelectedButton != null)
        {
            UpdateSelection(firstSelectedButton);
        }
        // 2. We search for every button in the scene
        everyButton = Object.FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (Button button in everyButton)
        {
            if (button != null)
            {
                // Subscription unity event when clicking
                button.onClick.AddListener(() => RegisterClick(button.gameObject));
            }
        }
    }
    // Register as lastSelectedButton any button when clicked
    private void RegisterClick(GameObject clickedButton)
    {
        lastSelectedButton = clickedButton;
    }


    // Selecting a button
    public void UpdateSelection(GameObject selectedButton)
    {
        lastSelectedButton = selectedButton;
        EventSystem.current.SetSelectedGameObject(selectedButton);
    }
    // Restores selection
    private void RestoreSelection()
    {
        if (lastSelectedButton != null && IsGameObjectValid(lastSelectedButton))
        {
            UpdateSelection(lastSelectedButton);
        }
        else if (firstSelectedButton != null && IsGameObjectValid(firstSelectedButton))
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

    // Checks for valid button component
    private bool IsButtonComponentValid(Button button)
    {
        bool valid = false;

        if ( (button != null && button.interactable) && button.gameObject.activeInHierarchy)
        {
            valid = true;
        }

        return valid;
    }
    // Checks for valid gameobject
    private bool IsGameObjectValid(GameObject gameObject)
    {
        bool valid = false;

        if (gameObject != null)
        {
            Button button = gameObject.GetComponent<Button>();
            valid = IsButtonComponentValid(button);
        }

        return valid;
    }
    // Detection for lost selection
    void LateUpdate()
    {
        // We restore selection if we detect that selection is lost
        if (EventSystem.current != null)
        {
            GameObject current = EventSystem.current.currentSelectedGameObject;

            // Si la selección se pierde o el botón actual se desactiva
            if (current == null || !IsGameObjectValid(current))
            {
                RestoreSelection();
            }
        }
    }
}
