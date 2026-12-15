using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{
    // GameObject references
    [SerializeField] GameObject Door;
    [SerializeField] Button GettingIn;
    [SerializeField] Button GettingOut;
    [SerializeField] TextMeshProUGUI TextState;




    // States
    public enum DoorState { CLOSED, OPENING, OPEN, CLOSING}
    DoorState doorState = DoorState.CLOSED; // Starts closed

    // Time
    [Header("Transition Settings")]
    [SerializeField] private float openingDuration = 2f; // No debe ser menor que 0
    [SerializeField] private float closingDuration = 2f; // No debe ser menor que 0

    private Coroutine transitionCoroutine; // Coroutine reference

    // Door transition
    private Vector3 closedPosition;
    private Vector3 openPosition;
    [SerializeField] private float openRange = -0.8f; // Max range to open




    // We save initial and final positions
    private void Start()
    {
        closedPosition = Door.transform.position;
        openPosition = new Vector3(closedPosition.x, openRange, closedPosition.z);
    }




    // Listeners
    private void OnEnable()
    {
        GettingIn.onClick.AddListener(OnCharacterApproached);
        GettingOut.onClick.AddListener(OnCharacterLeft);
    }

    private void OnDisable()
    {
        GettingIn.onClick.RemoveListener(OnCharacterApproached);
        GettingOut.onClick.RemoveListener(OnCharacterLeft);

        // Cancelamos cualquier transición pendiente.
        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
            transitionCoroutine = null;
        }
    }




    // Listeners connection
    private void OnCharacterApproached()
    {
        switch (doorState)
        {
            case DoorState.CLOSED:
            case DoorState.CLOSING:
                ChangeState(DoorState.OPENING);
                break;
        }
    }

    private void OnCharacterLeft()
    {
        switch (doorState)
        {
            case DoorState.OPEN:
            case DoorState.OPENING:
                ChangeState(DoorState.CLOSING);
                break;
        }
    }




    // Change State
    private void ChangeState(DoorState newState)
    {
        // We avoid transitions in the same state
        if (doorState != newState)
        {
            ExitState(); // Applies the exititing state logic

            doorState = newState; // Changes the state

            EnterState(newState); // Applies the entering state logic
        }
    }

    // Enter State Logic
    private void EnterState(DoorState newState)
    {
        switch (newState)
        {
            case DoorState.CLOSED:
                TextState.text = "La puerta está cerrada.";
                break;

            case DoorState.OPENING:
                TextState.text = "La puerta está abriéndose.";
                transitionCoroutine = StartCoroutine(WaitForTransition(openingDuration, DoorState.OPEN));
                break;

            case DoorState.CLOSING:
                TextState.text = "La puerta está cerrándose.";
                transitionCoroutine = StartCoroutine(WaitForTransition(closingDuration, DoorState.CLOSED));
                break;

            case DoorState.OPEN:
                TextState.text = "La puerta está abierta.";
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

    // State Transition Coroutine
    private IEnumerator WaitForTransition(float duration, DoorState targetState)
    {
        Vector3 startPosition = Door.transform.position;

        // Determinamos la posición final según el estado al que queremos llegar.
        Vector3 targetPosition = targetState == DoorState.OPEN
            ? openPosition
            : closedPosition;

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float progress = elapsedTime / duration;

            Door.transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        Door.transform.position = targetPosition;

        transitionCoroutine = null; // Coroutine ended
        ChangeState(targetState); // Changing to final state
    }
}
