using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KahootQuestionUI : MonoBehaviour
{
    private const int MIN_ANSWERS = 2;
    private const int MAX_ANSWERS = 4;

    [Header("Question UI")]
    [SerializeField] private TMP_Text questionNumberText;
    [SerializeField] private TMP_InputField statementInput;
    [SerializeField] private Button deleteQuestionButton;

    [Header("Answers")]
    [SerializeField] private KahootAnswerUI[] answerEntries;
    [SerializeField] private Button addAnswerButton;
    [SerializeField] private ToggleGroup correctAnswerGroup;

    [Header("Duration")]
    [SerializeField] private TMP_Dropdown durationDropdown;

    private readonly List<KahootAnswerUI> answers = new List<KahootAnswerUI>();

    private KahootCreator owner;
    private int questionNumber;

    public int QuestionNumber => questionNumber;
    public IReadOnlyList<KahootAnswerUI> Answers => answers;

    private void Awake()
    {
        addAnswerButton.onClick.AddListener(AddAnswer);
        deleteQuestionButton.onClick.AddListener(DeleteQuestion);

        InitializeDurationDropdown();
        InitializeAnswers();
        UpdateAnswerButtons();
    }

    private void OnDestroy()
    {
        addAnswerButton.onClick.RemoveListener(AddAnswer);
        deleteQuestionButton.onClick.RemoveListener(DeleteQuestion);
    }

    public void Initialize(KahootCreator owner, int questionNumber)
    {
        this.owner = owner;

        UpdateQuestionNumber(questionNumber);
    }

    private void InitializeAnswers()
    {
        answers.Clear();

        correctAnswerGroup.allowSwitchOff = false;

        for (int i = 0; i < answerEntries.Length; i++)
        {
            KahootAnswerUI answer = answerEntries[i];

            bool isInitiallyActive = i < MIN_ANSWERS;

            answer.gameObject.SetActive(isInitiallyActive);

            if (isInitiallyActive)
            {
                answer.Initialize(this, correctAnswerGroup);
                answers.Add(answer);
            }
        }

        if (answers.Count > 0)
        {
            answers[0].SetCorrect(true);
        }
    }

    private void InitializeDurationDropdown()
    {
        durationDropdown.ClearOptions();

        List<string> durations = new List<string>
        {
            "5 seconds",
            "10 seconds",
            "15 seconds",
            "20 seconds",
            "30 seconds",
            "45 seconds",
            "60 seconds",
            "90 seconds"
        };

        durationDropdown.AddOptions(durations);
        durationDropdown.SetValueWithoutNotify(4);
        durationDropdown.RefreshShownValue();
    }

    private void AddAnswer()
    {
        if (answers.Count < MAX_ANSWERS)
        {
            KahootAnswerUI newAnswer = null;

            for (int i = 0; i < answerEntries.Length && newAnswer == null; i++)
            {
                if (!answers.Contains(answerEntries[i]))
                {
                    newAnswer = answerEntries[i];
                }
            }

            if (newAnswer != null)
            {
                newAnswer.gameObject.SetActive(true);
                newAnswer.Initialize(this, correctAnswerGroup);

                answers.Add(newAnswer);
            }

            UpdateAnswerButtons();
        }
    }

    public void RemoveAnswer(KahootAnswerUI answer)
    {
        if (answers.Count > MIN_ANSWERS && answers.Contains(answer))
        {
            bool removedAnswerWasCorrect = answer.IsCorrect;

            answers.Remove(answer);
            answer.gameObject.SetActive(false);

            if (removedAnswerWasCorrect)
            {
                answers[0].SetCorrect(true);
            }

            UpdateAnswerButtons();
        }
    }

    private void UpdateAnswerButtons()
    {
        bool canAddAnswer = answers.Count < MAX_ANSWERS;
        bool canRemoveAnswer = answers.Count > MIN_ANSWERS;

        addAnswerButton.interactable = canAddAnswer;

        for (int i = 0; i < answers.Count; i++)
        {
            answers[i].SetDeleteButtonInteractable(canRemoveAnswer);
        }
    }

    public void UpdateQuestionNumber(int number)
    {
        questionNumber = number;
        questionNumberText.text = $"Question #{questionNumber}";
    }

    private void DeleteQuestion()
    {
        owner.RemoveQuestion(this);
    }

    public bool Validate(out string validationError)
    {
        validationError = string.Empty;

        if (string.IsNullOrWhiteSpace(statementInput.text))
        {
            validationError = $"Question {questionNumber} has an empty statement.";
        }
        else if (answers.Count < MIN_ANSWERS || answers.Count > MAX_ANSWERS)
        {
            validationError = $"Question {questionNumber} must have between 2 and 4 answers.";
        }
        else
        {
            int correctAnswerCount = 0;

            for (int i = 0; i < answers.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(answers[i].AnswerText))
                {
                    validationError = $"Question {questionNumber} contains an empty answer.";
                }

                if (answers[i].IsCorrect)
                {
                    correctAnswerCount++;
                }
            }

            if (string.IsNullOrEmpty(validationError) && correctAnswerCount != 1)
            {
                validationError = $"Question {questionNumber} must have exactly one correct answer.";
            }
        }

        return string.IsNullOrEmpty(validationError);
    }

    public KahootQuestionDTO GetQuestionDTO()
    {
        KahootQuestionDTO question = new KahootQuestionDTO();

        question.statement = statementInput.text;
        question.answers = new List<string>();
        question.correctAnswerIndex = -1;
        question.duration = GetSelectedDuration();

        for (int i = 0; i < answers.Count; i++)
        {
            question.answers.Add(answers[i].AnswerText);

            if (answers[i].IsCorrect)
            {
                question.correctAnswerIndex = i;
            }
        }

        return question;
    }

    private float GetSelectedDuration()
    {
        float duration = 0f;

        string selectedOption = durationDropdown.options[durationDropdown.value].text;
        string numericValue = selectedOption.Replace(" seconds", "");

        float.TryParse(numericValue, out duration);

        return duration;
    }
}
