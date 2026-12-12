using System.Collections;
using UnityEngine;

public class PlayerGrowth : MonoBehaviour
{
    [SerializeField] private int potionId = 10;
    [SerializeField] private float scaleMultiplier = 2f;
    [SerializeField] private float duration = 2f;

    void Start() { Inventory.Instance.ItemUsed += OnItemUsed; }
    void OnDestroy() { if (Inventory.Instance != null) Inventory.Instance.ItemUsed -= OnItemUsed; }

    void OnItemUsed(int id)
    {
        if (id == potionId) StartCoroutine(Grow());
    }

    IEnumerator Grow()
    {
        Vector3 from = transform.localScale;
        Vector3 to = from * scaleMultiplier;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            transform.localScale = Vector3.Lerp(from, to, t / duration);
            yield return null;
        }
        transform.localScale = to;
    }
}