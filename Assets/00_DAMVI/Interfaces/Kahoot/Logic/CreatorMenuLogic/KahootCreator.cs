using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KahootCreator : MonoBehaviour, IPanelLifecycle
{
    [Header("Creator UI")]
    [SerializeField] private TMP_InputField titleInput;
    [SerializeField] private RectTransform content;
    [SerializeField] private Button addQuestionButton;
    [SerializeField] private Button saveButton; // Botón de guardado
    [SerializeField] private Transform belowPanel; // Panel referencia para que se instancien debajo

    [Header("Save Feedback")]
    [SerializeField] private GameObject saveMessagePanel;
    [SerializeField] private float saveMessageDuration = 3f;

    [Header("Question Prefab")]
    [SerializeField] private KahootQuestionUI questionPrefab;

    [Header("Navigation")]
    [SerializeField] private SelectionControllerImproved selectionController;
    [SerializeField] private Button backButton;

    private readonly List<KahootQuestionUI> questions =
        new List<KahootQuestionUI>();

    private Coroutine saveMessageCoroutine;




    private void Awake()
    {
        addQuestionButton.onClick.AddListener(AddQuestion);
        saveButton.onClick.AddListener(SaveKahoot);

        saveMessagePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        addQuestionButton.onClick.RemoveListener(AddQuestion);
        saveButton.onClick.RemoveListener(SaveKahoot);
    }




    // Creates a new question and places it before the Add Question button.
    private void AddQuestion()
    {
        KahootQuestionUI newQuestion = Instantiate(questionPrefab, content);

        // Se coloca exactamente un puesto por debajo de panel de referencia
        newQuestion.transform.SetSiblingIndex(belowPanel.GetSiblingIndex() + 1);

        questions.Insert(0, newQuestion);
        newQuestion.Initialize(this, questions.Count);
        UpdateQuestionNumbers();
    }


    // Removes a question from the collection and updates the remaining numbers.
    public void RemoveQuestion(KahootQuestionUI question)
    {
        if (questions.Contains(question))
        {
            questions.Remove(question);

            Destroy(question.gameObject);

            UpdateQuestionNumbers();
        }
    }

    // Updates the displayed number of every question.
    private void UpdateQuestionNumbers()
    {
        for (int i = 0; i < questions.Count; i++)
        {
            // Empieza siempre en 1 para la de abajo y sube hacia arriba (2, 3, 4...)
            questions[i].UpdateQuestionNumber(questions.Count - i);
        }
    }


    // Validates the complete form and creates the Kahoot.
    private void SaveKahoot()
    {
        bool isValid = ValidateCreator();

        if (isValid)
        {
            KahootDTO kahoot = BuildKahootDTO();

            string kahootId;

            bool created = KahootPersistance.Instance.CreateKahoot(
                kahoot,
                out kahootId
            );

            if (created)
            {
                Debug.Log(
                    $"[KahootCreator] Kahoot created successfully. ID: {kahootId}"
                );

                ResetCreator();

                ShowSuccessMessage();

                KahootEvents.Instance.NotifyKahootSaved();
            }
            else
            {
                Debug.LogWarning(
                    $"[KahootCreator] Kahoot could not be completely saved. ID: {kahootId}"
                );
            }
        }
    }

    // Clears the form and prepares it for a new Kahoot.
    private void ResetCreator()
    {
        for (int i = 0; i < questions.Count; i++)
        {
            Destroy(questions[i].gameObject);
        }

        questions.Clear();

        titleInput.SetTextWithoutNotify(string.Empty);

        AddQuestion();
    }

    // Displays a temporary save confirmation.
    private void ShowSuccessMessage()
    {
        saveMessagePanel.SetActive(true);

        if (saveMessageCoroutine != null)
        {
            StopCoroutine(saveMessageCoroutine);
        }

        saveMessageCoroutine = StartCoroutine(
            HideSuccessMessage()
        );
    }

    // Hides the save confirmation after the configured duration.
    private IEnumerator HideSuccessMessage()
    {
        yield return new WaitForSecondsRealtime(saveMessageDuration);

        saveMessagePanel.SetActive(false);

        saveMessageCoroutine = null;
    }

    // Validates the title and every question before persistence.
    private bool ValidateCreator()
    {
        bool isValid = true;

        if (string.IsNullOrWhiteSpace(titleInput.text))
        {
            Debug.LogWarning(
                "[KahootCreator] The Kahoot title cannot be empty."
            );

            isValid = false;
        }

        if (questions.Count == 0)
        {
            Debug.LogWarning(
                "[KahootCreator] The Kahoot must contain at least one question."
            );

            isValid = false;
        }

        for (int i = 0; i < questions.Count; i++)
        {
            bool questionIsValid = questions[i].Validate(
                out string validationError
            );

            if (!questionIsValid)
            {
                Debug.LogWarning(
                    $"[KahootCreator] {validationError}"
                );

                isValid = false;
            }
        }

        return isValid;
    }

    // Builds the Kahoot DTO from the title and all question DTOs.
    private KahootDTO BuildKahootDTO()
    {
        KahootDTO kahoot = new KahootDTO
        {
            title = titleInput.text.Trim(),
            questions = new List<KahootQuestionDTO>()
        };

        // Recorremos al revés para guardar desde la Pregunta 1 hasta la última
        for (int i = questions.Count - 1; i >= 0; i--)
        {
            KahootQuestionDTO question = questions[i].GetQuestionDTO();

            kahoot.questions.Add(question);
        }

        return kahoot;
    }

    // Interface implementation
    public void OnPanelOpened()
    {
        if (questions.Count == 0)
        {
            AddQuestion();
        }

        // Navigation
        selectionController.UpdateSelection(backButton.gameObject);
    }
    public void OnPanelClosed()
    {
        // Nothing does, stays the info if we leave the panel.
    }
}
