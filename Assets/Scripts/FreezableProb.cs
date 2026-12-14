using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FreezableProp : MonoBehaviour
{
    public string[] triggerTags = { "Player"};
    public float wakeImpulse = 1.0f;
    public float settleSpeed = 0.15f;
    public float settleTime = 0.75f;

    Rigidbody rb;
    Vector3 startPos;
    Quaternion startRot;
    bool frozen;
    bool supported;
    float stillTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.rotation;
        Freeze();
    }

    void OnCollisionEnter(Collision c)
    {
        if (!frozen) return;

        // Ignore other props so a nudge doesn't spread along the shelf
        if (c.collider.GetComponentInParent<FreezableProp>() != null) return;

        foreach (var t in triggerTags)
        {
            if (c.collider.CompareTag(t)) { Unfreeze(); return; }
        }

        if (c.impulse.magnitude >= wakeImpulse) Unfreeze();
    }

    void OnCollisionStay(Collision c)
    {
        foreach (var contact in c.contacts)
        {
            if (contact.normal.y > 0.5f) { supported = true; return; }
        }
    }

    void FixedUpdate()
    {
        if (frozen) { supported = false; return; }

        bool still = rb.linearVelocity.magnitude < settleSpeed &&
                     rb.angularVelocity.magnitude < settleSpeed;

        stillTimer = (still && supported) ? stillTimer + Time.fixedDeltaTime : 0f;
        supported = false;

        if (stillTimer >= settleTime) Freeze();
    }

    public void Freeze()
    {
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.constraints = RigidbodyConstraints.FreezeAll;
        frozen = true;
        stillTimer = 0f;
    }

    public void Unfreeze()
    {
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.None;
        rb.WakeUp();
        frozen = false;
        stillTimer = 0f;
    }

    public void ResetProp()
    {
        Debug.Log("ResetProp called on " + name, this);
        Debug.Log(System.Environment.StackTrace);
        Freeze();
        transform.SetPositionAndRotation(startPos, startRot);
    }
        
}