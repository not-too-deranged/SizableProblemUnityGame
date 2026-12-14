
using UnityEngine;

public class audio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip scrapingSound;
    public AudioClip placementSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float scrapingVolume = 0.4f;

    [Range(0f, 1f)]
    public float placementVolume = 0.6f;

    [Header("Movement Detection")]
    public float movementThreshold = 0.01f;

    private AudioSource audioSource;
    private Vector3 previousPosition;
    private bool isMoving;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.loop = true;
        audioSource.minDistance = 2f;
        audioSource.maxDistance = 8f;

        previousPosition = transform.position;
    }

    void Update()
    {
        float distance = Vector3.Distance(
            transform.position,
            previousPosition
        );

        bool moving = distance > movementThreshold;

        if (moving && !isMoving)
        {
            if (scrapingSound != null)
            {
                audioSource.clip = scrapingSound;
                audioSource.volume = scrapingVolume;
                audioSource.Play();
            }
        }

        if (!moving && isMoving)
        {
            audioSource.Stop();

            if (placementSound != null)
            {
                audioSource.PlayOneShot(
                    placementSound,
                    placementVolume
                );
            }
        }

        isMoving = moving;
        previousPosition = transform.position;
    }
}

