using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlowerPot : MonoBehaviour
{
    [SerializeField] private int[] ingredientIds = new int[3];
    [SerializeField] private GameObject flower;
    [SerializeField] private float growTime = 2f;
    [SerializeField] private string successMessage = "The flower has bloomed";
    [SerializeField] private int rewardItemId = -1;
    [SerializeField] private float useDistance = 3f;

    private Transform player;
    private bool planted;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogError("FlowerPot: no object tagged Player found");
    }

    void Update()
    {
        if (planted || player == null) return;
        if (Vector3.Distance(player.position, transform.position) > useDistance) return;

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            Debug.Log("FlowerPot: F pressed in range");
            TryPlant();
        }
    }

    void TryPlant()
    {
        foreach (int id in ingredientIds)
        {
            if (!Inventory.Instance.Has(id))
            {
                Inventory.Instance.ShowMessage("You are missing ingredients");
                return;
            }
        }

        foreach (int id in ingredientIds) Inventory.Instance.Use(id);

        planted = true;
        Inventory.Instance.ShowMessage(successMessage);
        StartCoroutine(Grow());
    }

    IEnumerator Grow()
    {
        Vector3 fullScale = flower.transform.localScale;
        flower.transform.localScale = Vector3.zero;
        flower.SetActive(true);

        for (float t = 0; t < growTime; t += Time.deltaTime)
        {
            flower.transform.localScale = Vector3.Lerp(Vector3.zero, fullScale, t / growTime);
            yield return null;
        }
        flower.transform.localScale = fullScale;

        if (rewardItemId >= 0)
            Inventory.Instance.Grant(rewardItemId);
    }
}