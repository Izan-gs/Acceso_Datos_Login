using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayManager : MonoBehaviour
{
    [Header("UI - General")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statementText;

    [Header("UI - Score")]
    [SerializeField] private TMP_Text correctAnswersText;
    [SerializeField] private TMP_Text incorrectAnswersText;

    [Header("UI - Answers")]
    [SerializeField] private Button[] answerButtons;
    [SerializeField] private TMP_Text[] answerTexts;

    [Header("Answer Feedback")]
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color incorrectColor = Color.red;

    private Color[] originalButtonColors;

    [Header("Gameplay Settings")]
    [SerializeField] private float answerFeedbackDuration = 1f;

    [Header("UI - Results")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalCorrectAnswersText;
    [SerializeField] private TMP_Text finalIncorrectAnswersText;
    [SerializeField] private TMP_Text finalTimeText;
    [SerializeField] private TMP_Text finalPositionText;
    [SerializeField] private Button returnToMenuButton;

    private KahootDTO currentKahoot;
    private string currentUsername;

    private int currentQuestionIndex;
    private int correctAnswers;
    private int incorrectAnswers;

    private float remainingTime;
    private float totalCompletionTime;
    private int totalScore;

    private bool isQuestionActive;
    private bool isGameActive;

    private void Start()
    {
        InitializeGame();
    }

    private void Update()
    {
        if (isGameActive)
        {
            totalCompletionTime += Time.deltaTime;

            if (isQuestionActive)
            {
                UpdateTimer();
            }
        }
    }

    private void OnEnable()
    {
        if (returnToMenuButton != null)
        {
            returnToMenuButton.onClick.AddListener(ReturnToMainMenu);
        }
    }

    private void OnDisable()
    {
        if (returnToMenuButton != null)
        {
            returnToMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        }
    }

    #region Initialization

    private void InitializeGame()
    {
        if (GameSessionContext.HasActiveSession)
        {
            currentKahoot = GameSessionContext.Kahoot;
            currentUsername = GameSessionContext.Username;

            currentQuestionIndex = 0;
            correctAnswers = 0;
            incorrectAnswers = 0;
            totalCompletionTime = 0f;
            totalScore = 0;

            originalButtonColors = new Color[answerButtons.Length];

            for (int i = 0; i < answerButtons.Length; i++)
            {
                originalButtonColors[i] =
                    answerButtons[i].GetComponent<Image>().color;
            }

            isGameActive = true;

            titleText.text = currentKahoot.title;

            resultsPanel.SetActive(false);
            UpdateScoreUI();
            InitializeAnswerButtons();
            LoadQuestion();
        }
        else
        {
            Debug.LogError("No active game session found.");
        }
    }

    private void InitializeAnswerButtons()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerIndex = i;

            answerButtons[i].transition = Selectable.Transition.None;

            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(answerIndex)
            );
        }
    }

    #endregion

    #region Question Management

    private void LoadQuestion()
    {
        if (currentQuestionIndex < currentKahoot.questions.Count)
        {
            KahootQuestionDTO question =
                currentKahoot.questions[currentQuestionIndex];

            statementText.text = question.statement;

            progressText.text =
                $"Question {currentQuestionIndex + 1} / {currentKahoot.questions.Count}";

            remainingTime = question.duration;

            UpdateTimerUI();
            ConfigureAnswers(question);

            isQuestionActive = true;
        }
        else
        {
            FinishGame();
        }
    }

    private void ConfigureAnswers(KahootQuestionDTO question)
    {
        ResetAnswerColors();

        for (int i = 0; i < answerButtons.Length; i++)
        {
            bool hasAnswer = i < question.answers.Count;

            answerButtons[i].gameObject.SetActive(hasAnswer);

            if (hasAnswer)
            {
                answerTexts[i].text = question.answers[i];
                answerButtons[i].interactable = true;
            }
        }
    }

    #endregion

    #region Timer

    private void UpdateTimer()
    {
        float deltaTime = Mathf.Min(Time.deltaTime, remainingTime);

        remainingTime -= deltaTime;

        UpdateTimerUI();

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            HandleQuestionTimeout();
        }
    }

    private void UpdateTimerUI()
    {
        timerText.text = Mathf.CeilToInt(remainingTime).ToString();
    }

    private void HandleQuestionTimeout()
    {
        isQuestionActive = false;
        incorrectAnswers++;

        KahootQuestionDTO question =
            currentKahoot.questions[currentQuestionIndex];

        HighlightAnswers(-1, question.correctAnswerIndex);

        UpdateScoreUI();
        DisableAnswerButtons();

        Invoke(nameof(AdvanceQuestion), answerFeedbackDuration);
    }

    #endregion

    #region Answer Evaluation

    private void SelectAnswer(int answerIndex)
    {
        if (isQuestionActive)
        {
            isQuestionActive = false;

            KahootQuestionDTO question =
                currentKahoot.questions[currentQuestionIndex];

            EvaluateAnswer(answerIndex, question.correctAnswerIndex);

            DisableAnswerButtons();

            Invoke(nameof(AdvanceQuestion), answerFeedbackDuration);
        }
    }

    private void EvaluateAnswer(int selectedIndex, int correctIndex)
    {
        if (selectedIndex == correctIndex)
        {
            correctAnswers++;

            KahootQuestionDTO question =
                currentKahoot.questions[currentQuestionIndex];

            float timePercentage =
                Mathf.Clamp01(remainingTime / question.duration);

            int questionScore =
                Mathf.RoundToInt(1000f * timePercentage);

            totalScore += questionScore;
        }
        else
        {
            incorrectAnswers++;
        }

        HighlightAnswers(selectedIndex, correctIndex);
        UpdateScoreUI();
    }

    private void HighlightAnswers(int selectedIndex, int correctIndex)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Image buttonImage = answerButtons[i].GetComponent<Image>();

            if (i == correctIndex)
            {
                buttonImage.color = correctColor;
            }
            else if (i == selectedIndex)
            {
                buttonImage.color = incorrectColor;
            }
        }
    }

    private void DisableAnswerButtons()
    {
        foreach (Button button in answerButtons)
        {
            button.interactable = false;
        }
    }

    private void UpdateScoreUI()
    {
        correctAnswersText.text = $"Correct: {correctAnswers}";
        incorrectAnswersText.text = $"Incorrect: {incorrectAnswers}";
    }

    private void ResetAnswerColors()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].GetComponent<Image>().color =
                originalButtonColors[i];
        }
    }

    #endregion

    #region Progression

    private void AdvanceQuestion()
    {
        currentQuestionIndex++;
        LoadQuestion();
    }

    #endregion

    #region Results

    private void FinishGame()
    {
        isGameActive = false;
        isQuestionActive = false;

        CancelInvoke(nameof(AdvanceQuestion));

        int leaderboardPosition = SaveLeaderboardEntry();

        ShowResults(leaderboardPosition);
    }

    private void ShowResults(int leaderboardPosition)
    {
        resultsPanel.SetActive(true);

        int totalQuestions = currentKahoot.questions.Count;

        float scorePercentage = 0f;

        if (totalQuestions > 0)
        {
            scorePercentage =
                (float)correctAnswers / totalQuestions * 100f;
        }

        finalScoreText.text =
            $"FINAL SCORE\n{totalScore:N0} points\n{scorePercentage:0}%";

        finalCorrectAnswersText.text =
            $"Correct Answers: <color=#{ColorUtility.ToHtmlStringRGB(correctColor)}>{correctAnswers}</color>";

        finalIncorrectAnswersText.text =
            $"Incorrect Answers: <color=#{ColorUtility.ToHtmlStringRGB(incorrectColor)}>{incorrectAnswers}</color>";

        int minutes = Mathf.FloorToInt(totalCompletionTime / 60f);
        int seconds = Mathf.FloorToInt(totalCompletionTime % 60f);

        finalTimeText.text =
            $"Completion Time: {minutes:00}:{seconds:00}";

        if (leaderboardPosition > 0)
        {
            finalPositionText.text =
                $"Leaderboard Position: #{leaderboardPosition}";
        }
        else
        {
            finalPositionText.text =
                "Leaderboard Position: Not available";
        }
    }

    private int SaveLeaderboardEntry()
    {
        int playerPosition = 0;

        LeaderboardDTO leaderboard =
            KahootPersistance.Instance.XML.LoadLeaderboard(
                GameSessionContext.KahootId
            );

        if (leaderboard != null)
        {
            if (leaderboard.entries == null)
            {
                leaderboard.entries = new List<LeaderboardEntryDTO>();
            }

            LeaderboardEntryDTO newEntry = new LeaderboardEntryDTO
            {
                playerName = currentUsername,
                score = totalScore,
                completionTime = totalCompletionTime
            };

            leaderboard.entries.Add(newEntry);

            leaderboard.entries.Sort(CompareLeaderboardEntries);

            bool saved =
                KahootPersistance.Instance.XML.SaveLeaderboard(leaderboard);

            if (saved)
            {
                for (int i = 0; i < leaderboard.entries.Count; i++)
                {
                    if (ReferenceEquals(leaderboard.entries[i], newEntry))
                    {
                        playerPosition = i + 1;
                    }
                }

                Debug.Log("Leaderboard entry saved successfully.");
            }
            else
            {
                Debug.LogError("Could not save leaderboard entry.");
            }
        }
        else
        {
            Debug.LogError("Could not load the Kahoot leaderboard.");
        }

        return playerPosition;
    }

    private int CompareLeaderboardEntries(
    LeaderboardEntryDTO a,
    LeaderboardEntryDTO b)
    {
        int scoreComparison = b.score.CompareTo(a.score);

        int comparisonResult = scoreComparison;

        if (scoreComparison == 0)
        {
            comparisonResult =
                a.completionTime.CompareTo(b.completionTime);
        }

        return comparisonResult;
    }

    private void ReturnToMainMenu()
    {
        KahootSceneManager.Instance.LoadMainMenu();
    }
    #endregion
}
