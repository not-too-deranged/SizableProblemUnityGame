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
    public float zoomSpeed = 0.01f;
    public float zoomSmoothTime = 0.15f;

    [Header("Manual orbit")]
    public float sensitivity = 0.15f;
    public float minPitch = 15f;
    public float maxPitch = 80f;

    [Header("Collision")]
    public float collisionBuffer = 0.3f;
    public float castRadius = 0.2f;
    public float ignoreNearPlayerRadius = 2f;   
    public bool ignoreMovableBodies = true;     

    private readonly RaycastHit[] hits = new RaycastHit[16];


    private float yaw, targetDistance, distanceVel;

    void Start()
    {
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
        Vector3 pivot = player.transform.position + Vector3.up * height;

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
        transform.position = pivot + rot * Vector3.back * FreeDistance(pivot, rot);
        transform.rotation = rot;
    }

    float FreeDistance(Vector3 pivot, Quaternion rot)
    {
        if (obstacleMask.value == 0) return distance;

        Vector3 dir = rot * Vector3.back;
        int n = Physics.SphereCastNonAlloc(pivot, castRadius, dir, hits, distance,
                                        obstacleMask, QueryTriggerInteraction.Ignore);

        Vector3 playerPos = player.transform.position;
        float best = float.MaxValue;

        for (int i = 0; i < n; i++)
        {
            Collider c = hits[i].collider;
            if (c.transform.IsChildOf(player.transform)) continue;

            if (ignoreMovableBodies && c.attachedRigidbody != null && !c.attachedRigidbody.isKinematic)
                continue;

            Vector3 closest = c.ClosestPoint(playerPos);
            if ((closest - playerPos).sqrMagnitude < ignoreNearPlayerRadius * ignoreNearPlayerRadius)
                continue;

            if (hits[i].distance < best) best = hits[i].distance;
        }

        if (best == float.MaxValue) return distance;
        return Mathf.Clamp(best - collisionBuffer, minDistance, distance);
    }
}