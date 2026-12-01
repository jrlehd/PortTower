using UnityEngine;

//카메라 컨트롤러
public class CameraController : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.25f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);
    Vector3 currentVelocity = Vector3.zero;

    void LateUpdate()
    {
        FollowTarget();
    }

    //카메라 추적
    void FollowTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
    }
}
