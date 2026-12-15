using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    // GameObject references
    [SerializeField] Transform cameraTransform;
    [SerializeField] Button SpawnDistraction;
    [SerializeField] Button LoseDistraction;
    [SerializeField] TextMeshProUGUI TextState;




    // States
    public enum CameraState { IDLE, MOVING, CHASING}
    CameraState cameraState = CameraState.IDLE; // Starts idle




    // Time
    [Header("Transition Settings")]
    [SerializeField] private float idleDuration = 2f; // No debe ser menor que 0
    [SerializeField] private float movingDuration = 4f; // No debe ser menor que 0
    [SerializeField] private float movingDistractionDuration = 5f; // No debe ser menor que 0
    // Speed
    [SerializeField] private float chaseSpeed = 130f;

    private Coroutine transitionCoroutine; // Coroutine reference



    // Camera movement points
    [Header("Patrol Points")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    private Transform nextPatrolPoint;

    // Distraction
    [Header("Distraction")]
    [SerializeField] private Transform distractionPoint;
    [SerializeField] private float fieldOfView = 60f;
    [SerializeField] private float viewDistance = 10f;





    private Quaternion rotationTarget; // The target to look at, it can be a point or a distraction
    private bool isPatrolMovement; // Establish if it is a patrol or chasing movement



    // 
    private void Start()
    {
        cameraTransform.rotation = GetTargetRotation(pointA.position);
        nextPatrolPoint = pointB;

        EnterState(CameraState.IDLE);
    }




    // Listeners
    private void OnEnable()
    {
        SpawnDistraction.onClick.AddListener(OnSpawnDistraction);
        LoseDistraction.onClick.AddListener(OnLoseDistraction);
    }

    private void OnDisable()
    {
        SpawnDistraction.onClick.RemoveListener(OnSpawnDistraction);
        LoseDistraction.onClick.RemoveListener(OnLoseDistraction);

        ExitState();
    }

    //
    private void Update()
    {
        bool isVisible = IsDistractionVisible();

        if (isVisible && cameraState != CameraState.CHASING)
        {
            ChangeState(CameraState.CHASING);
        }
        else if (!isVisible && cameraState == CameraState.CHASING)
        {
            rotationTarget = GetTargetRotation(distractionPoint.position);
            isPatrolMovement = false;

            ChangeState(CameraState.MOVING);
        }
    }




    #region Distraction events
    // 
    private void OnSpawnDistraction()
    {
        distractionPoint.gameObject.SetActive(true);
    }
    // 
    private void OnLoseDistraction()
    {
        distractionPoint.gameObject.SetActive(false);
    }
    #endregion




    #region StateManagement
    // Change State
    private void ChangeState(CameraState newState)
    {
        // We avoid transitions in the same state
        if (cameraState != newState)
        {
            ExitState(); // Applies the exititing state logic

            cameraState = newState; // Changes the state

            EnterState(newState); // Applies the entering state logic
        }
    }

    // Enter State Logic
    private void EnterState(CameraState newState)
    {
        switch (newState)
        {
            case CameraState.IDLE:

                TextState.text = "La cámara está vigilando.";

                transitionCoroutine = StartCoroutine(WaitForIdle());

                break;

            case CameraState.MOVING:

                TextState.text = "La cámara está desplazándose.";

                float duration = isPatrolMovement
                    ? movingDuration
                    : movingDistractionDuration;

                transitionCoroutine = StartCoroutine(
                    WaitForTransition(rotationTarget, duration)
                );

                break;

            case CameraState.CHASING:

                TextState.text = "La cámara está siguiendo una distracción.";

                transitionCoroutine = StartCoroutine(ChaseDistraction());

                break;
        }
    }

    // Exit State Logic
    private void ExitState()
    {
        // Cancel the coroutine from the previous state, if exists.
        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
            transitionCoroutine = null;
        }
    }
    #endregion




    #region Corutines
    // IDLE
    private IEnumerator WaitForIdle()
    {
        yield return new WaitForSeconds(idleDuration);

        rotationTarget = GetTargetRotation(nextPatrolPoint.position);
        isPatrolMovement = true;

        transitionCoroutine = null;

        ChangeState(CameraState.MOVING);
    }

    // MOVING
    private IEnumerator WaitForTransition(Quaternion targetRotation, float duration)
    {
        Quaternion startRotation = cameraTransform.rotation;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float progress = elapsedTime / duration;

            cameraTransform.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                progress
            );

            yield return null;
        }

        cameraTransform.rotation = targetRotation;

        if (isPatrolMovement)
        {
            nextPatrolPoint = nextPatrolPoint == pointA ? pointB : pointA;
        }

        transitionCoroutine = null;

        ChangeState(CameraState.IDLE);
    }

    // CHASING
    private IEnumerator ChaseDistraction()
    {
        while (cameraState == CameraState.CHASING)
        {
            Quaternion targetRotation = GetTargetRotation(distractionPoint.position);

            cameraTransform.rotation = Quaternion.RotateTowards(
                cameraTransform.rotation,
                targetRotation,
                chaseSpeed * Time.deltaTime
            );

            yield return null;
        }
    }
    #endregion




    // Visibility detection
    private bool IsDistractionVisible()
    {
        bool isVisible = false;

        if (distractionPoint.gameObject.activeInHierarchy)
        {
            Vector3 direction = distractionPoint.position - cameraTransform.position;

            float distance = direction.magnitude;

            float dot = Vector3.Dot(
                cameraTransform.forward,
                direction.normalized
            );

            float minDot = Mathf.Cos(fieldOfView * 0.5f * Mathf.Deg2Rad);

            isVisible = distance <= viewDistance && dot >= minDot;
        }

        return isVisible;
    }


    // Calculates the rotation
    private Quaternion GetTargetRotation(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - cameraTransform.position;

        return Quaternion.LookRotation(direction);
    }

    // Se llama automáticamente cuando se modifica en el inspector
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
