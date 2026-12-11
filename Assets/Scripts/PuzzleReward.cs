using UnityEngine;

public class PuzzleReward : MonoBehaviour
{
    public int rewardItemId; // 0-9, which inventory slot this puzzle gives
    private bool completed;

    public void CompletePuzzle()
    {
        if (completed) return;
        completed = true;
        Inventory.Instance.Grant(rewardItemId);
    }
}