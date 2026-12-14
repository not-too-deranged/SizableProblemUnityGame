using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    public Transform scaleSource;          
    public LayerMask obstacleMask;

    [Header("Framing (values at the starting character size)")]
    public float distance = 10f;
    public float height = 1f;
    public float pitch = 45f;

    [Header("Zoom (at starting size)")]
    public float minDistance = 3f;
    public float maxDistance = 20f;
    public float zoomSpeed = 0.01f;
    public float zoomSmoothTime = 0.15f;

    [Header("Manual orbit")]
    public float sensitivity = 0.15f;
    public float minPitch = 15f;
    public float maxPitch = 80f;

    [Header("Collision (at starting size)")]
    public float collisionBuffer = 0.3f;
    public float castRadius = 0.2f;
    public float ignoreNearPlayerRadius = 2f;
    public bool ignoreMovableBodies = true;

    [Header("Size change")]
    public float scaleSmoothTime = 0.4f;

    private readonly RaycastHit[] hits = new RaycastHit[16];

    private float yaw, targetDistance, distanceVel;
    private float baseScale, scaleFactor = 1f, scaleVel;

    Transform ScaleTransform => scaleSource != null ? scaleSource : player.transform;

    void Start()
    {
        baseScale = Mathf.Max(ScaleTransform.lossyScale.y, 0.0001f);

        Vector3 pivot = player.transform.position + Vector3.up * height;
        Vector3 toCam = transform.position - pivot;

        distance = Mathf.Clamp(toCam.magnitude, minDistance, maxDistance);
        targetDistance = distance;

        Vector3 e = transform.eulerAngles;
        yaw = e.y;
        pitch = Mathf.Clamp(NormalizeAngle(e.x), minPitch, maxPitch);
    }

    static float NormalizeAngle(float a)
    {
        return a > 180f ? a - 360f : a;
    }

    void LateUpdate()
    {
        if (player == null) return;

        float targetScale = ScaleTransform.lossyScale.y / baseScale;
        scaleFactor = Mathf.SmoothDamp(scaleFactor, targetScale, ref scaleVel, scaleSmoothTime);
        float s = scaleFactor;

        Vector3 pivot = player.transform.position + Vector3.up * (height * s);

        var mouse = Mouse.current;
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
                targetDistance = Mathf.Clamp(targetDistance - scroll * zoomSpeed,
                                             minDistance, maxDistance);

            if (mouse.rightButton.isPressed)
            {
                Vector2 d = mouse.delta.ReadValue();
                yaw += d.x * sensitivity;
                pitch = Mathf.Clamp(pitch - d.y * sensitivity, minPitch, maxPitch);
            }
        }
        distance = Mathf.SmoothDamp(distance, targetDistance, ref distanceVel, zoomSmoothTime);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = pivot + rot * Vector3.back * FreeDistance(pivot, rot, s);
        transform.rotation = rot;
    }

    float FreeDistance(Vector3 pivot, Quaternion rot, float s)
    {
        float scaledDistance = distance * s;
        if (obstacleMask.value == 0) return scaledDistance;

        Vector3 dir = rot * Vector3.back;
        int n = Physics.SphereCastNonAlloc(pivot, castRadius * s, dir, hits, scaledDistance,
                                           obstacleMask, QueryTriggerInteraction.Ignore);

        Vector3 playerPos = player.transform.position;
        float ignoreR = ignoreNearPlayerRadius * s;
        float best = float.MaxValue;

        for (int i = 0; i < n; i++)
        {
            Collider c = hits[i].collider;
            if (c.transform.IsChildOf(player.transform)) continue;

            if (ignoreMovableBodies && c.attachedRigidbody != null && !c.attachedRigidbody.isKinematic)
                continue;

            Vector3 closest = c.ClosestPoint(playerPos);
            if ((closest - playerPos).sqrMagnitude < ignoreR * ignoreR)
                continue;

            if (hits[i].distance < best) best = hits[i].distance;
        }

        if (best == float.MaxValue) return scaledDistance;
        return Mathf.Clamp(best - collisionBuffer * s, minDistance * s, scaledDistance);
    }
}