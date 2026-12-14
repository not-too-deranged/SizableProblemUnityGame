using UnityEngine;
using UnityEngine.InputSystem;

public class PotionCrafting : MonoBehaviour
{
    [SerializeField] private int[] ingredientIds;
    [SerializeField] private int potionItemId = 10;
    [SerializeField] private float useDistance = 3f;

    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogError("PotionCrafting: no object tagged Player found");
    }

    void Update()
    {
        if (player == null) return;
        if (Vector3.Distance(player.position, transform.position) > useDistance) return;

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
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

        Inventory.Instance.Grant(potionItemId);
    }
}