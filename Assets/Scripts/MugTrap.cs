using UnityEngine;
using UnityEngine.AI;

public class MugTrap : MonoBehaviour
{
    public float trapDuration = 5f;
    bool used;

    void OnCollisionEnter(Collision c)
    {
        if (used) return;
        var agent = c.collider.GetComponentInParent<NavMeshAgent>();
        if (agent == null) return;

        used = true;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        agent.GetComponent<EnemyMovement>().enabled = false;

        // Pin the mug where it landed over the mouse
        var rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;   // use rb.velocity on older Unity versions
        rb.isKinematic = true;
        transform.position = new Vector3(agent.transform.position.x, transform.position.y, agent.transform.position.z);
        transform.rotation = Quaternion.Euler(180f, 0f, 0f);   // upside down over the mouse
    }
}