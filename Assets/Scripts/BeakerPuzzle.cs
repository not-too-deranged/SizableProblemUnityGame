using UnityEngine;

public class BeakerPuzzle : MonoBehaviour
{
    [SerializeField] private PlaceSpot[] spots = new PlaceSpot[7];
    [SerializeField] private Beaker[] beakers = new Beaker[7];
    [SerializeField] private float tolerance = 0.3f;   // max distance from the spot (ignores height)
    [SerializeField] private float holdTime = 0.5f;    // must stay correct this long

    private float correctTimer;
    private bool solved;

    void Start()
    {
        Debug.Log("BeakerPuzzle started");
    }

    void Update()
    {
        if (solved) return;

        if (AllBeakersCorrect())
        {
            correctTimer += Time.deltaTime;
            if (correctTimer >= holdTime) Solve();
        }
        else
        {
            correctTimer = 0f;
        }
    }

    bool AllBeakersCorrect()
    {
        foreach (var b in beakers)
        {
            Vector3 target = spots[b.correctSpotIndex].transform.position;
            Vector3 pos = b.transform.position;
            Vector2 flatDiff = new Vector2(pos.x - target.x, pos.z - target.z);
            if (flatDiff.magnitude > tolerance) return false;
        }
        return true;
    }

    void Solve()
    {
        solved = true;
        Debug.Log("Puzzle solved!");
        GetComponent<PuzzleReward>().CompletePuzzle();
    }
}