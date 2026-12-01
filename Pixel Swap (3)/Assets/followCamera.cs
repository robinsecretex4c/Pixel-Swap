using UnityEngine;

public class followCamera : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;
    public float SmoothSpeed = 0.125f;


    private void FixedUpdate()
    {
        Vector3 desiredPosition = player.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, SmoothSpeed);
        transform.position = smoothedPosition;
    }
}
