using UnityEngine;

public class DistractionMover : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float movementDistance = 5f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float movement = Mathf.PingPong(
            Time.time * speed,
            movementDistance
        );

        transform.position = startPosition + Vector3.forward * movement;
    }
}
