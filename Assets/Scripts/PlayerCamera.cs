using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    // Player
    public Transform target;
    
    public float delayTime = 0.3f; 
    
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        // It doesnt do anything if there is not target (player)
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, delayTime);
    }
}