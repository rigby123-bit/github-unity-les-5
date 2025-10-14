using UnityEngine;
public class SpinObject : MonoBehaviour
{
    public float rotationSpeed = 50f; // Speed of rotation in degrees per second
    void Update()
    {
        // Rotate the object around its Y axis at the specified speed
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
