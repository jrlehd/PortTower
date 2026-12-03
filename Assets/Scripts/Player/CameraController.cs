using UnityEngine;

//카메라 컨트롤러
public class CameraController : MonoBehaviour
{
    public Transform target;
    public SpriteRenderer mapRenderer;
    public float smoothTime = 0.25f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);
    public bool useBounds = true;
    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -5f;
    public float maxY = 5f;
    Vector3 currentVelocity = Vector3.zero;
    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        UpdateCameraBounds();
    }

    void LateUpdate()
    {
        FollowTarget();
    }

    //맵 크기에 맞춰 카메라 경계 자동 계산
    public void UpdateCameraBounds()
    {
        if (mapRenderer == null)
        {
            SpriteRenderer[] renderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].gameObject.name.Contains("Map_Base") == true)
                {
                    mapRenderer = renderers[i];
                    break;
                }
            }
        }

        if (mapRenderer == null || cam == null)
        {
            return;
        }

        Bounds b = mapRenderer.bounds;
        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        minX = b.min.x + camHalfWidth;
        maxX = b.max.x - camHalfWidth;
        minY = b.min.y + camHalfHeight;
        maxY = b.max.y - camHalfHeight;

        if (minX > maxX)
        {
            float centerX = b.center.x;
            minX = centerX;
            maxX = centerX;
        }

        if (minY > maxY)
        {
            float centerY = b.center.y;
            minY = centerY;
            maxY = centerY;
        }
    }

    //카메라 추적 및 경계 제한
    void FollowTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = target.position + offset;
        Vector3 smoothedPos = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);

        if (useBounds == true)
        {
            smoothedPos.x = Mathf.Clamp(smoothedPos.x, minX, maxX);
            smoothedPos.y = Mathf.Clamp(smoothedPos.y, minY, maxY);
        }

        transform.position = smoothedPos;
    }
}
