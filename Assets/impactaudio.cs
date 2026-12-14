
using UnityEngine;
using System.Collections.Generic;

public class impactaudio : MonoBehaviour
{
    public AudioClip impactSound;

    private AudioSource audioSource;

    private HashSet<Collider> objectsHit = new HashSet<Collider>();

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (objectsHit.Contains(collision.collider))
            return;

        objectsHit.Add(collision.collider);

        if (impactSound != null)
        {
            audioSource.PlayOneShot(impactSound);
        }
    }
}
