using UnityEngine;
using UnityEngine.InputSystem;

public class PotionCrafting : MonoBehaviour
{
    [SerializeField] private int[] ingredientIds; 
    [SerializeField] private int potionId = 10;
    private bool playerNear;

    void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) playerNear = true; }
    void OnTriggerExit(Collider other)  { if (other.CompareTag("Player")) playerNear = false; }

    void Update()
    {
        if (playerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            Craft();
    }

    void Craft()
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
        Inventory.Instance.Grant(potionId); 
    }
}