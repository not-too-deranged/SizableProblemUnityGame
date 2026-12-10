using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
 // Reference to the player's transform.
 public Transform player;

 // Reference to the NavMeshAgent component for pathfinding.
 private NavMeshAgent navMeshAgent;

 // Start is called before the first frame update.
 void Start()
    {
 // Get and store the NavMeshAgent component attached to this object.
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

   public float stopDistance = 1.2f;

   void Update()
   {
      if (player == null) return;

      float dist = Vector3.Distance(transform.position, player.position);
      if (dist > stopDistance)
      {
         navMeshAgent.isStopped = false;
         navMeshAgent.SetDestination(player.position);
      }
      else
      {
         navMeshAgent.isStopped = true;
      }
}
}