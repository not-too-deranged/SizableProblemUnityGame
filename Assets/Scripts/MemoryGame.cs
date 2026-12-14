using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryGame : MonoBehaviour
{
    [SerializeField] private int totalPairs = 3;
    [SerializeField] private float showTime = 1f;
    [SerializeField] private float flipTime = 0.3f;

    private readonly List<MemoryCard> open = new List<MemoryCard>();
    private int matched;
    private bool busy;

    public void CardGrabbed(MemoryCard card)
    {
        if (busy) return;
        card.Flip(true);
        open.Add(card);
        if (open.Count == 2) StartCoroutine(CheckPair());
    }

    IEnumerator CheckPair()
    {
        busy = true;
        MemoryCard a = open[0], b = open[1];
        yield return new WaitForSeconds(flipTime + showTime);

        if (a.pairId == b.pairId)
        {
            a.Locked = true;
            b.Locked = true;
            matched++;
            if (matched >= totalPairs)
                GetComponent<PuzzleReward>().CompletePuzzle();
        }
        else
        {
            a.Flip(false);
            b.Flip(false);
        }
        open.Clear();
        busy = false;
    }
}