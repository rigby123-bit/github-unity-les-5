using UnityEngine;

public class BackAndForthMover : MonoBehaviour
{
    public Vector3 direction = Vector3.right; // Direction of movement
    public float distance = 5f;               // Total distance to move
    public float speed = 2f;                  // Speed of movement

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        direction.Normalize(); // Ensure direction is normalized
    }

    void Update()
    {
        float movement = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + direction * movement;
    }
}