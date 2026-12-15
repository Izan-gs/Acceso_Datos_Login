using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PlayManager : MonoBehaviour, IPanelLifecycle
{
    [Header("UI Controls - Inputs & Buttons")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private Button playButton;

    [Header("UI Grid Setup")]
    [SerializeField] private Transform gridContentContainer; // Objeto "Content" con el Grid Layout
    [SerializeField] private GameObject kahootCardPrefab;    // El prefab de la tarjeta

    [Header("State Tracking")]
    private string currentUsername = "";
    private KahootEntry selectedKahoot;
    private KahootCardUI selectedCard = null;

    [Header("Navigation")]
    [SerializeField] private SelectionControllerImproved selectionController;
    [SerializeField] private Button backButton;

    // Lista para controlar las tarjetas instanciadas y poder limpiarlas
    private readonly List<GameObject> spawnedCards = new List<GameObject>();

    private const string UsernameKey = "KahootUsername";




    private void OnEnable()
    {
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.AddListener(OnUsernameChanged);
        }

        if (playButton != null)
        {
            playButton.onClick.AddListener(StartGame);
        }

        if (KahootEvents.Instance != null)
        {
            KahootEvents.Instance.KahootSaved += OnKahootSaved;
        }
    }

    private void OnDisable()
    {
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.RemoveListener(OnUsernameChanged);
        }

        if (playButton != null)
        {
            playButton.onClick.RemoveListener(StartGame);
        }

        if (KahootEvents.Instance != null)
        {
            KahootEvents.Instance.KahootSaved -= OnKahootSaved;
        }
    }




    #region Catalog Management (Grid & Prefabs)

    /// <summary>
    /// Limpia el contenedor e instancia los Kahoots encontrados en las carpetas.
    /// </summary>
    public void RefreshKahootCatalog()
    {
        string previousSelectedId = "";

        if (selectedKahoot != null)
        {
            previousSelectedId = selectedKahoot.KahootId;
        }

        ClearGrid();

        List<KahootEntry> availableKahoots =
            KahootPersistance.Instance.JSON.GetAvailableKahoots();

        foreach (KahootEntry entry in availableKahoots)
        {
            GameObject newCard = Instantiate(
                kahootCardPrefab,
                gridContentContainer
            );

            spawnedCards.Add(newCard);

            KahootCardUI cardScript = newCard.GetComponent<KahootCardUI>();

            cardScript.SetupCard(entry, this);

            if (entry.KahootId == previousSelectedId)
            {
                selectedKahoot = entry;
                selectedCard = cardScript;
            }
        }

        UpdatePlayButtonState();
    }

    private void ClearGrid()
    {
        foreach (GameObject card in spawnedCards)
        {
            if (card != null)
            {
                Destroy(card);
            }
        }

        spawnedCards.Clear();

        selectedKahoot = null;
        selectedCard = null;
    }

    private void OnKahootSaved()
    {
        RefreshKahootCatalog();
    }

    #endregion

    #region Selection & UI Logic

    /// <summary>
    /// Método que invocará la tarjeta pulsada por código.
    /// </summary>
    public void SelectKahoot(KahootEntry entry, KahootCardUI clickedCard)
    {
        selectedKahoot = entry;
        selectedCard = clickedCard;

        // Actualizamos el estado del botón de juego al cambiar la selección
        UpdatePlayButtonState();
    }

    private void OnUsernameChanged(string newName)
    {
        currentUsername = newName;

        // Guardar el nombre de forma persistente
        SaveUsername(currentUsername);

        // Volvemos a validar por si el usuario borró todo el texto
        UpdatePlayButtonState();
    }


    /// <summary>
    /// Centraliza la validación de si se puede jugar o no.
    /// Condiciones obligatorias: Un Kahoot seleccionado Y un nombre que no esté vacío
    /// </summary>
    private void UpdatePlayButtonState()
    {
        bool hasSelection = selectedKahoot != null;
        bool hasValidName = !string.IsNullOrWhiteSpace(currentUsername);

        if (playButton != null)
        {
            playButton.interactable = hasSelection && hasValidName;
        }
    }

    #endregion

    #region Persistence & Actions Shell

    private void LoadSavedUsername()
    {
        currentUsername = PlayerPrefs.GetString(UsernameKey, "");

        if (usernameInput != null)
        {
            usernameInput.SetTextWithoutNotify(currentUsername);
        }
    }

    private void SaveUsername(string name)
    {
        PlayerPrefs.SetString(UsernameKey, name);
        PlayerPrefs.Save();
    }

    #endregion

    #region Actions

    public void StartGame()
    {
        if (selectedKahoot != null &&
            !string.IsNullOrWhiteSpace(currentUsername))
        {
            GameSessionContext.StartSession(
                currentUsername.Trim(),
                selectedKahoot
            );

            Debug.Log(
                $"Game session prepared.\n" +
                $"Player: {GameSessionContext.Username}\n" +
                $"Kahoot: {GameSessionContext.Kahoot.title}\n" +
                $"ID: {GameSessionContext.KahootId}\n" +
                $"Questions: {GameSessionContext.Kahoot.questions.Count}"
            );

            // Loading Game Menu
            KahootSceneManager.Instance.LoadInGameMenu();
        }
    }

    #endregion

    // Interface implementation
    public void OnPanelOpened()
    {
        // Cargar username previo
        LoadSavedUsername();

        // Limpiar e inicializar el catálogo de Kahoots
        RefreshKahootCatalog();

        // Inicializar estado de los botones
        UpdatePlayButtonState();

        // Navigation
        selectionController.UpdateSelection(backButton.gameObject);
    }
    public void OnPanelClosed()
    {
        ClearGrid();
    }
}
