using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;

public class MugTrap : MonoBehaviour
{
    public float trapDuration = 5f;
    public float missResetDelay = 3f;   // time after landing before it resets

    Rigidbody rb;
    Vector3 startPos;
    Quaternion startRot;
    bool used;
    Coroutine missRoutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.rotation;
    }

    void OnCollisionEnter(Collision c)
    {   Debug.Log($"Mug hit: {c.collider.name} | tag: {c.collider.tag} | agent: {c.collider.GetComponentInParent<NavMeshAgent>() != null}");
        if (used) return;

        var agent = c.collider.GetComponentInParent<NavMeshAgent>();
        if (agent == null)
        {
            if (missRoutine != null) StopCoroutine(missRoutine);
            missRoutine = StartCoroutine(ResetAfter(missResetDelay));
            return;
        }

        if (missRoutine != null) StopCoroutine(missRoutine);
        used = true;
        StartCoroutine(TrapRoutine(agent));
    }

    IEnumerator TrapRoutine(NavMeshAgent agent)
    {
        var move = agent.GetComponent<EnemyMovement>();
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        move.enabled = false;
        agent.ResetPath();
        agent.enabled = false;

        var anim = agent.GetComponentInChildren<Animator>();
        if (anim != null) anim.speed = 0f; 

        rb.linearVelocity = Vector3.zero;  
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        transform.position = new Vector3(agent.transform.position.x, transform.position.y, agent.transform.position.z);
        transform.rotation = Quaternion.Euler(180f, 0f, 0f);

        yield return new WaitForSeconds(trapDuration);

  
    }

    IEnumerator ResetAfter(float t)
    {
        yield return new WaitForSeconds(t);
        ResetMug();
    }

    public void ResetMug()
    {
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;         
        transform.SetPositionAndRotation(startPos, startRot);
        rb.isKinematic = false;
        used = false;
    }
}