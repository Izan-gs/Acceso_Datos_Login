using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// The same logic as BackButton but for the menu ones
/// </summary>
public class MenuButton : MonoBehaviour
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
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        stateMachine.RequestState(targetState);
    }
}
