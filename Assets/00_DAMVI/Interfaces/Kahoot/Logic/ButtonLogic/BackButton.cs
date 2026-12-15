using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// The same logic as MenuButton but used to go back
/// </summary>
public class BackButton : MonoBehaviour
{
    [SerializeField] private MenuState targetState;

    private Button button;
    private UIStateMachine stateMachine;

    private void Awake()
    {
        button = GetComponent<Button>();
        stateMachine = FindFirstObjectByType<UIStateMachine>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(OnBackClicked);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnBackClicked);
    }

    private void OnBackClicked()
    {
        stateMachine.RequestState(targetState);
    }
}