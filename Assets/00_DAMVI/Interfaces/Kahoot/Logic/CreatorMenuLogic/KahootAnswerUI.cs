using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KahootAnswerUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField answerInput;
    [SerializeField] private Toggle correctAnswerToggle;
    [SerializeField] private Button deleteButton;

    private KahootQuestionUI owner;

    public string AnswerText => answerInput.text;
    public bool IsCorrect => correctAnswerToggle.isOn;

    public Toggle CorrectAnswerToggle => correctAnswerToggle;




    private void Awake()
    {
        deleteButton.onClick.AddListener(DeleteAnswer);
    }

    private void OnDestroy()
    {
        deleteButton.onClick.RemoveListener(DeleteAnswer);
    }




    public void Initialize(KahootQuestionUI owner, ToggleGroup toggleGroup)
    {
        this.owner = owner;

        answerInput.SetTextWithoutNotify(string.Empty);

        correctAnswerToggle.group = toggleGroup;
        correctAnswerToggle.SetIsOnWithoutNotify(false);
    }

    public void SetCorrect(bool isCorrect)
    {
        correctAnswerToggle.isOn = isCorrect;
    }

    private void DeleteAnswer()
    {
        owner.RemoveAnswer(this);
    }

    public void SetDeleteButtonInteractable(bool interactable)
    {
        deleteButton.interactable = interactable;
    }
}
