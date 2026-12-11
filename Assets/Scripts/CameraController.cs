using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    public LayerMask obstacleMask;

    [Header("Framing")]
    public float distance = 10f;
    public float height = 1f;
    public float pitch = 45f;

    [Header("Zoom")]
    public float minDistance = 3f;
    public float maxDistance = 20f;
    public float zoomSpeed = 0.01f;      // scroll units are ~120 per notch
    public float zoomSmoothTime = 0.15f;

    [Header("Manual orbit")]
    public float sensitivity = 0.15f;
    public float minPitch = 15f;
    public float maxPitch = 80f;

    [Header("Auto rotate")]
    public bool autoRotate = true;
    [Range(0.2f, 0.9f)] public float blockedFraction = 0.6f;
    [Range(0.5f, 1f)]   public float clearFraction   = 0.9f;
    public float searchStep = 15f;
    public float rotateSmoothTime = 0.25f;
    public float manualPauseTime = 1f;

    [Header("Collision")]
    public float collisionBuffer = 0.3f;
    public float castRadius = 0.2f;

    private float yaw, targetYaw, yawVel, lastManualTime = -10f;
    private float targetDistance, distanceVel;

    void Start()
    {
        Vector3 pivot = player.transform.position + Vector3.up * height;
        Vector3 toCam = transform.position - pivot;

        distance = Mathf.Clamp(toCam.magnitude, minDistance, maxDistance);
        targetDistance = distance;

        Vector3 e = transform.eulerAngles;
        yaw = targetYaw = e.y;
        pitch = Mathf.Clamp(NormalizeAngle(e.x), minPitch, maxPitch);
    }

    static float NormalizeAngle(float a)
    {
        return a > 180f ? a - 360f : a;
    }

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 pivot = player.transform.position + Vector3.up * height;

        var mouse = Mouse.current;

        // Zoom
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
                targetDistance = Mathf.Clamp(targetDistance - scroll * zoomSpeed,
                                             minDistance, maxDistance);
        }
        distance = Mathf.SmoothDamp(distance, targetDistance, ref distanceVel, zoomSmoothTime);

        if (mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 d = mouse.delta.ReadValue();
            targetYaw += d.x * sensitivity;
            pitch = Mathf.Clamp(pitch - d.y * sensitivity, minPitch, maxPitch);
            yaw = targetYaw;
            lastManualTime = Time.time;
        }
        else if (autoRotate && Time.time - lastManualTime > manualPauseTime)
        {
            if (FreeDistance(pivot, targetYaw) < distance * blockedFraction)
                targetYaw = FindClearYaw(pivot, targetYaw);
        }

        yaw = Mathf.SmoothDampAngle(yaw, targetYaw, ref yawVel, rotateSmoothTime);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        float dist = FreeDistance(pivot, yaw);
        transform.position = pivot + rot * Vector3.back * dist;
        transform.rotation = rot;
    }

    float FreeDistance(Vector3 pivot, float yawAngle)
    {
        Vector3 dir = Quaternion.Euler(pitch, yawAngle, 0f) * Vector3.back;
        if (obstacleMask.value != 0 &&
            Physics.SphereCast(pivot, castRadius, dir, out RaycastHit hit,
                               distance, obstacleMask, QueryTriggerInteraction.Ignore))
            return Mathf.Max(hit.distance - collisionBuffer, 0.5f);
        return distance;
    }

    float FindClearYaw(Vector3 pivot, float from)
    {
        for (float a = searchStep; a <= 180f; a += searchStep)
        {
            if (FreeDistance(pivot, from + a) >= distance * clearFraction) return from + a;
            if (FreeDistance(pivot, from - a) >= distance * clearFraction) return from - a;
        }
        return from;
    }
}