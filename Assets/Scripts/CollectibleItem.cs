using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public int itemId; // 0-9, must be unique and not used by another item

    public void Collect()
    {
        if (Inventory.Instance.Grant(itemId))
            Destroy(gameObject); // remove from the world
    }
}