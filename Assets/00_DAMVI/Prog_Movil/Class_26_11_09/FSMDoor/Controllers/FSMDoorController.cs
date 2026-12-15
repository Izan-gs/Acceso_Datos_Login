
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FSMDoorController : MonoBehaviour
{
    [Header("Component References")]
    [SerializeField] private GameObject doorMesh;
    [SerializeField] private Button buttonIn;
    [SerializeField] private Button buttonOut;
    [SerializeField] private TextMeshProUGUI textState;

    [Header("Movement Settings")]
    [SerializeField] private float openingDuration = 2f;
    [SerializeField] private float closingDuration = 2f;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, -1.6f, 0f);

    // Public access for FSM actions and decisions
    public GameObject DoorMesh => doorMesh;
    public TextMeshProUGUI TextState => textState;
    public float OpeningDuration => openingDuration;
    public float ClosingDuration => closingDuration;

    // Door movement positions (local space)
    [HideInInspector] public Vector3 closedLocalPosition;
    [HideInInspector] public Vector3 openLocalPosition;
    [HideInInspector] public Vector3 movementStartLocalPosition;

    // Button requests
    [HideInInspector] public bool wantsToOpen;
    [HideInInspector] public bool wantsToClose;

    // Movement timer
    [HideInInspector] public float currentTransitionTime;

    private void Start()
    {
        closedLocalPosition = doorMesh.transform.localPosition;
        openLocalPosition = closedLocalPosition + openOffset;

        movementStartLocalPosition = closedLocalPosition;
    }

    private void OnEnable()
    {
        if (buttonIn != null)
            buttonIn.onClick.AddListener(OnOpenButtonClicked);

        if (buttonOut != null)
            buttonOut.onClick.AddListener(OnCloseButtonClicked);
    }

    private void OnDisable()
    {
        if (buttonIn != null)
            buttonIn.onClick.RemoveListener(OnOpenButtonClicked);

        if (buttonOut != null)
            buttonOut.onClick.RemoveListener(OnCloseButtonClicked);
    }

    private void OnOpenButtonClicked()
    {
        wantsToOpen = true;
        wantsToClose = false;
    }

    private void OnCloseButtonClicked()
    {
        wantsToClose = true;
        wantsToOpen = false;
    }

    private void OnValidate()
    {
        openingDuration = Mathf.Max(0.01f, openingDuration);
        closingDuration = Mathf.Max(0.01f, closingDuration);
    }
}
