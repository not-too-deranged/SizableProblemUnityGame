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

    private bool playerNear;
    private bool planted;

    void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) playerNear = true; }
    void OnTriggerExit(Collider other)  { if (other.CompareTag("Player")) playerNear = false; }

    void Update()
    {
        if (planted || !playerNear) return;
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            TryPlant();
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
            Inventory.Instance.Grant(rewardItemId); // shows "Received [item]"
    }
}