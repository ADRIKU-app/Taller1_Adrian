using UnityEngine;

public class CameraFlow : MonoBehaviour
{

    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0,-1,-10);

    void LateUpdate()
    {
        if (target != null)
        {
           Vector3 desiredPosition = target.position + offset;

           Vector3 smoothPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

           transform.position = smoothPosition;
        }
    }
}
