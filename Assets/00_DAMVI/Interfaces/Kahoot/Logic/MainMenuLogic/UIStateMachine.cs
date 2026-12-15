using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// FSM para controlar los paneles y la transición de la escena MainMenu
/// </summary>
public class UIStateMachine : MonoBehaviour
{
    [System.Serializable]
    private class PanelConfig
    {
        public MenuState state;
        public CanvasGroup canvasGroup;
    }

    [Header("Panels")]
    [SerializeField] private List<PanelConfig> panels = new List<PanelConfig>();

    [Header("Initial State")]
    [SerializeField] private MenuState initialState = MenuState.MainMenu;

    [Header("Navigation")]
    [SerializeField] private SelectionControllerImproved selectionController;
    [SerializeField] private Button mainMenuButton;

    private readonly Dictionary<MenuState, PanelConfig> panelsByState =
        new Dictionary<MenuState, PanelConfig>();

    private MenuState currentState;
    private bool isTransitioning;
    private bool isInitialized;

    public MenuState CurrentState => currentState;
    public bool IsTransitioning => isTransitioning;




    private void Awake()
    {
        InitializePanels();
    }




    private void InitializePanels()
    {
        panelsByState.Clear();

        // Navigation
        selectionController.UpdateSelection(mainMenuButton.gameObject);

        // Register panel configurations.
        foreach (PanelConfig panelConfig in panels)
        {
            if (panelConfig != null && panelConfig.canvasGroup != null)
            {
                if (!panelsByState.ContainsKey(panelConfig.state))
                {
                    panelsByState.Add(panelConfig.state, panelConfig);
                }
                else
                {
                    Debug.LogError(
                        $"Duplicate panel configuration for state: {panelConfig.state}.",
                        this
                    );
                }
            }
            else
            {
                Debug.LogError("A panel configuration or its CanvasGroup is missing.", this);
            }
        }

        // Hide all registered panels.
        foreach (PanelConfig panelConfig in panelsByState.Values)
        {
            SetPanelVisibility(panelConfig, false);
        }

        // Display the initial panel.
        if (panelsByState.TryGetValue(initialState, out PanelConfig initialPanel))
        {
            currentState = initialState;
            SetPanelVisibility(initialPanel, true);

            IPanelLifecycle lifecycle = GetPanelLifecycle(initialPanel);

            if (lifecycle != null)
            {
                lifecycle.OnPanelOpened();
            }

            isInitialized = true;
        }
        else
        {
            Debug.LogError(
                $"Initial panel configuration was not found: {initialState}.",
                this
            );
        }
    }




    private IPanelLifecycle GetPanelLifecycle(PanelConfig panelConfig)
    {
        return panelConfig.canvasGroup.GetComponent<IPanelLifecycle>();
    }




    // Main function to change state
    public void RequestState(MenuState newState)
    {
        if (isInitialized && !isTransitioning && currentState != newState)
        {
            if (UITransition.Instance != null &&
                panelsByState.TryGetValue(currentState, out PanelConfig currentPanel) &&
                panelsByState.TryGetValue(newState, out PanelConfig nextPanel))
            {
                StartCoroutine(TransitionRoutine(currentPanel, nextPanel));
            }
            else
            {
                Debug.LogError(
                    $"Cannot transition from {currentState} to {newState}. Check panel configurations and UITransition.",
                    this
                );
            }
        }
    }




    private IEnumerator TransitionRoutine(
    PanelConfig currentPanel,
    PanelConfig nextPanel)
    {
        isTransitioning = true;

        yield return UITransition.Instance.PlayTransition(() =>
        {
            // Close current panel.
            IPanelLifecycle currentLifecycle = GetPanelLifecycle(currentPanel);

            if (currentLifecycle != null)
            {
                currentLifecycle.OnPanelClosed();
            }

            SetPanelVisibility(currentPanel, false);

            // Open next panel.
            SetPanelVisibility(nextPanel, true);

            IPanelLifecycle nextLifecycle = GetPanelLifecycle(nextPanel);

            if (nextLifecycle != null)
            {
                nextLifecycle.OnPanelOpened();
            }

            // Change state
            currentState = nextPanel.state;
        });

        isTransitioning = false;
    }




    private void SetPanelVisibility(PanelConfig panelConfig, bool isVisible)
    {
        CanvasGroup canvasGroup = panelConfig.canvasGroup;

        canvasGroup.alpha = isVisible ? 1f : 0f;
        canvasGroup.interactable = isVisible;
        canvasGroup.blocksRaycasts = isVisible;
    }
}
