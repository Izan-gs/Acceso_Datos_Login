using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KahootCardUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button cardButton;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text questionsText;

    private KahootEntry kahootEntry;
    private PlayManager manager;

    private void OnEnable()
    {
        if (cardButton != null)
        {
            cardButton.onClick.RemoveListener(OnCardSelected);
            cardButton.onClick.AddListener(OnCardSelected);
        }
    }

    private void OnDisable()
    {
        if (cardButton != null)
        {
            cardButton.onClick.RemoveListener(OnCardSelected);
        }
    }

    /// <summary>
    /// Método para inicializar la tarjeta con los datos esenciales del Kahoot.
    /// </summary>
    public void SetupCard(KahootEntry entry, PlayManager selectorManager)
    {
        kahootEntry = entry;
        manager = selectorManager;

        titleText.text = entry.Kahoot.title;
        questionsText.text = $"{entry.Kahoot.questions.Count} Qs";
    }

    /// <summary>
    /// Método que se ejecuta automáticamente al pulsar el botón
    /// </summary>
    private void OnCardSelected()
    {
        if (manager != null && kahootEntry != null)
        {
            // Avisamos al manager de qué archivo JSON se ha seleccionado
            manager.SelectKahoot(kahootEntry, this);
        }
    }
}
