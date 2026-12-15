using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FSMCameraController : MonoBehaviour
{
    // References
    [Header("References")]
    public Transform cameraTransform;
    public TextMeshProUGUI textState;

    // Distraction Buttons
    [Header("Distraction Buttons")]
    public Button showDistractionButton;
    public Button hideDistractionButton;

    // Patrol Points
    [Header("Patrol Points")]
    public Transform pointA;
    public Transform pointB;
    public Transform nextPatrolPoint;

    // Distraction
    [Header("Distraction")]
    public Transform distractionPoint;

    // Transition Settings
    [Header("Transition Settings")]
    public float idleDuration = 2f;
    public float movingDuration = 4f;
    public float movingDistractionDuration = 5f;

    // Chase Settings
    [Header("Chase Settings")]
    public float chaseSpeed = 130f;

    // Detection Settings
    [Header("Detection Settings")]
    public float fieldOfView = 60f;
    public float viewDistance = 10f;

    // Runtime Data
    [Header("Runtime Data")]
    public float currentTransitionTime;
    public Quaternion startRotation;
    public Quaternion rotationTarget;
    public bool isPatrolMovement;
    public Vector3 lastKnownPosition;

    private void OnEnable()
    {
        if (showDistractionButton != null)
        {
            showDistractionButton.onClick.AddListener(ShowDistraction);
        }

        if (hideDistractionButton != null)
        {
            hideDistractionButton.onClick.AddListener(HideDistraction);
        }
    }


    private void OnDisable()
    {
        if (showDistractionButton != null)
        {
            showDistractionButton.onClick.RemoveListener(ShowDistraction);
        }

        if (hideDistractionButton != null)
        {
            hideDistractionButton.onClick.RemoveListener(HideDistraction);
        }
    }

    private void Start()
    {
        cameraTransform.rotation = GetTargetRotation(pointA.position);
        nextPatrolPoint = pointB;
    }

    public void ShowDistraction()
    {
        if (distractionPoint != null)
        {
            distractionPoint.gameObject.SetActive(true);
        }
    }


    public void HideDistraction()
    {
        if (distractionPoint != null)
        {
            distractionPoint.gameObject.SetActive(false);
        }
    }

    public Quaternion GetTargetRotation(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - cameraTransform.position;

        return Quaternion.LookRotation(direction);
    }


    private void OnValidate()
    {
        idleDuration = Mathf.Max(0f, idleDuration);
        movingDuration = Mathf.Max(0.01f, movingDuration);
        movingDistractionDuration = Mathf.Max(0.01f, movingDistractionDuration);

        chaseSpeed = Mathf.Max(0f, chaseSpeed);
        fieldOfView = Mathf.Clamp(fieldOfView, 0f, 360f);
        viewDistance = Mathf.Max(0f, viewDistance);
    }
}
