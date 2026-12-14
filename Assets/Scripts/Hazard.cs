using UnityEngine;

public class InstantKill : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(float.MaxValue);
    }
}