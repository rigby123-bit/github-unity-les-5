using UnityEngine;

public class CircularMovement : MonoBehaviour
{
    public float radius = 5f;          // Radius of the circle
    public float speed = 2f;           // Speed of rotation (in radians per second)
    public Vector3 center = Vector3.zero; // Center point of the circle

    private float angle = 0f;          // Current angle

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        // Update position relative to center
        transform.position = new Vector3(center.x + x, transform.position.y, center.z + z);
    }
}
