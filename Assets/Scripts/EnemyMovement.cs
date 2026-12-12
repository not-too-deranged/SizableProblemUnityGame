using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
 // Reference to the player's transform.
 public Transform player;
   public float sampleRadius = 3f;
   public float stopDistance = 1.2f;
   public float repathInterval = 0.2f;

 // Reference to the NavMeshAgent component for pathfinding.
 private NavMeshAgent navMeshAgent;
 private float nextRepath;

 // Start is called before the first frame update.
 void Start()
    {
 // Get and store the NavMeshAgent component attached to this object.
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null || Time.time < nextRepath) return;
        nextRepath = Time.time + repathInterval;

        if (NavMesh.SamplePosition(player.position, out NavMeshHit hit, sampleRadius, NavMesh.AllAreas))
        {
            navMeshAgent.isStopped = false;
            navMeshAgent.SetDestination(hit.position);
        }
    }
}