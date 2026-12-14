using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    public Transform scaleSource;
    public LayerMask obstacleMask;           // must contain your walls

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

    [Header("Pan around walls (maxPanAngle 0 = off)")]
    [Range(0.2f, 0.95f)] public float blockedFraction = 0.35f;
    [Range(0.5f, 1f)]    public float clearFraction   = 0.85f;
    public float searchStep = 10f;
    public float panSmoothTime = 0.6f;
    public float blockedDelay = 0.8f;
    public float maxPanAngle = 60f;

    [Header("Collision (at starting size)")]
    public float collisionBuffer = 0.3f;
    public float castRadius = 0.2f;
    public float ignoreNearPlayerRadius = 2f;   // only applies to objects with a Rigidbody
    public bool ignoreMovableBodies = true;
    public float collisionPushInTime = 0.12f;   // 0 = instant
    public float collisionRecoverTime = 0.8f;   // how slowly it eases back out

    [Header("Size change")]
    public float scaleSmoothTime = 0.4f;

    private readonly RaycastHit[] hits = new RaycastHit[16];

    private float userYaw, offset, offsetTarget, offsetVel, lastSign = 1f;
    private float blockedTimer;
    private float targetDistance, distanceVel;
    private float curDist, curDistVel;
    private float baseScale, scaleFactor = 1f, scaleVel;

    Transform ScaleTransform => scaleSource != null ? scaleSource : player.transform;

    void Start()
    {
        baseScale = Mathf.Max(ScaleTransform.lossyScale.y, 0.0001f);

        Vector3 pivot = player.transform.position + Vector3.up * height;
        distance = Mathf.Clamp((transform.position - pivot).magnitude, minDistance, maxDistance);
        targetDistance = distance;

        Vector3 e = transform.eulerAngles;
        userYaw = e.y;
        pitch = Mathf.Clamp(NormalizeAngle(e.x), minPitch, maxPitch);
    }

    static float NormalizeAngle(float a) => a > 180f ? a - 360f : a;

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
            {
                // if a wall has pushed the camera in, zoom from where it actually is
                float actual = curDist / s;
                if (scroll > 0f && curDist > 0f && actual < targetDistance)
                {
                    targetDistance = actual;
                    distance = actual;
                    distanceVel = 0f;
                }
                targetDistance = Mathf.Clamp(targetDistance - scroll * zoomSpeed, minDistance, maxDistance);
            }

            if (mouse.rightButton.isPressed)
            {
                Vector2 d = mouse.delta.ReadValue();
                userYaw += d.x * sensitivity;
                pitch = Mathf.Clamp(pitch - d.y * sensitivity, minPitch, maxPitch);
            }
        }
        distance = Mathf.SmoothDamp(distance, targetDistance, ref distanceVel, zoomSmoothTime);
        float wanted = distance * s;

        // Decide pan offset (hysteresis + delay)
        float userFree = FreeDistance(pivot, userYaw, wanted, s);
        if (userFree >= wanted * clearFraction)
        {
            offsetTarget = 0f;
            blockedTimer = 0f;
        }
        else
        {
            float curFree = FreeDistance(pivot, userYaw + offsetTarget, wanted, s);
            if (curFree < wanted * blockedFraction)
            {
                blockedTimer += Time.deltaTime;
                if (blockedTimer >= blockedDelay)
                {
                    offsetTarget = FindClearOffset(pivot, wanted, s);
                    blockedTimer = 0f;
                }
            }
            else blockedTimer = 0f;
        }

        offset = Mathf.SmoothDampAngle(offset, offsetTarget, ref offsetVel, panSmoothTime);

        float yaw = userYaw + offset;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);

        float freeDist = FreeDistance(pivot, yaw, wanted, s);
        if (curDist <= 0f) curDist = freeDist;
        float smooth = freeDist < curDist ? collisionPushInTime : collisionRecoverTime;
        curDist = Mathf.SmoothDamp(curDist, freeDist, ref curDistVel, smooth);

        transform.position = pivot + rot * Vector3.back * curDist;
        transform.rotation = rot;
    }

    float FindClearOffset(Vector3 pivot, float wanted, float s)
    {
        float need = wanted * clearFraction;
        for (float a = searchStep; a <= maxPanAngle; a += searchStep)
        {
            bool plus  = FreeDistance(pivot, userYaw + a, wanted, s) >= need;
            bool minus = FreeDistance(pivot, userYaw - a, wanted, s) >= need;

            if (plus && minus) return a * lastSign;
            if (plus)  { lastSign =  1f; return  a; }
            if (minus) { lastSign = -1f; return -a; }
        }
        return offsetTarget; // nowhere clear: stay, collision push-in handles it
    }

    float FreeDistance(Vector3 pivot, float yawAngle, float wanted, float s)
    {
        if (obstacleMask.value == 0) return wanted;

        Vector3 dir = Quaternion.Euler(pitch, yawAngle, 0f) * Vector3.back;
        int n = Physics.SphereCastNonAlloc(pivot, castRadius * s, dir, hits, wanted,
                                           obstacleMask, QueryTriggerInteraction.Ignore);

        Vector3 playerPos = player.transform.position;
        float ignoreR = ignoreNearPlayerRadius * s;
        float best = float.MaxValue;

        for (int i = 0; i < n; i++)
        {
            Collider c = hits[i].collider;
            if (c.transform.IsChildOf(player.transform)) continue;

            Rigidbody rb = c.attachedRigidbody;
            if (rb != null)
            {
                if (ignoreMovableBodies && !rb.isKinematic) continue;
                Vector3 closest = c.ClosestPoint(playerPos);
                if ((closest - playerPos).sqrMagnitude < ignoreR * ignoreR) continue;
            }

            if (hits[i].distance < best) best = hits[i].distance;
        }

        if (best == float.MaxValue) return wanted;
        return Mathf.Clamp(best - collisionBuffer * s, minDistance * s * 0.5f, wanted);
    }
}