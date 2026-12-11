using UnityEngine;

public class QueenPuzzle : MonoBehaviour
{
    [SerializeField] private Transform boardOrigin;   // corner of square a1
    [SerializeField] private Transform queen;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private int boardSize = 8;

    [Tooltip("Squares to visit, in order. x = file (0 = a), y = rank (0 = rank 1)")]
    [SerializeField] private Vector2Int[] sequence;

    [SerializeField] private float settleTime = 0.5f;     // queen must rest on a square this long
    [SerializeField] private bool requireQueenMoves = true;
    [SerializeField] private BasicWalker walker;

    private Vector2Int candidate = new Vector2Int(-1, -1);
    private Vector2Int lastConfirmed = new Vector2Int(-1, -1);
    private float timer;
    private int nextIndex;
    private bool solved;
    private Vector3 queenStartPos;
    private Quaternion queenStartRot;
    private Rigidbody queenRb;

    void Start()
    {
        queenStartPos = queen.position;
        queenStartRot = queen.rotation;
        queenRb = queen.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (solved) return;

        if (walker != null && walker.GrabbedRb == queenRb)
        {
            candidate = new Vector2Int(-1, -1);
            timer = 0f;
            return; // being carried: ignore
        }

        Vector2Int cell = GetCell();
        if (cell != candidate) { candidate = cell; timer = 0f; return; }

        timer += Time.deltaTime;
        if (timer < settleTime || !IsOnBoard(cell) || cell == lastConfirmed) return;

        ConfirmMove(cell);
    }

    Vector2Int GetCell()
    {
        Vector3 local = boardOrigin.InverseTransformPoint(queen.position);
        return new Vector2Int(Mathf.FloorToInt(local.x / cellSize),
                              Mathf.FloorToInt(local.z / cellSize));
    }

    bool IsOnBoard(Vector2Int c) =>
        c.x >= 0 && c.y >= 0 && c.x < boardSize && c.y < boardSize;

    bool IsQueenMove(Vector2Int from, Vector2Int to)
    {
        int dx = Mathf.Abs(to.x - from.x), dy = Mathf.Abs(to.y - from.y);
        return dx == 0 || dy == 0 || dx == dy;
    }

    void ConfirmMove(Vector2Int cell)
    {
        bool legal = lastConfirmed.x < 0 || !requireQueenMoves || IsQueenMove(lastConfirmed, cell);
        lastConfirmed = cell;
        Debug.Log("Queen on " + (char)('a' + cell.x) + (cell.y + 1));

        if (legal && cell == sequence[nextIndex])
        {
            nextIndex++;
            if (nextIndex >= sequence.Length) Solve();
        }
        else
        {
            Debug.Log("Wrong move, queen returns to start");
            ResetQueen();
        }
    }

    void Solve()
    {
        solved = true;
        Debug.Log("Queen puzzle solved!");
        GetComponent<PuzzleReward>().CompletePuzzle();
    }

    void OnDrawGizmosSelected()
    {
        if (boardOrigin == null) return;
        Gizmos.color = Color.cyan;
        for (int i = 0; i <= boardSize; i++)
        {
            Vector3 a = boardOrigin.TransformPoint(new Vector3(i * cellSize, 0.02f, 0));
            Vector3 b = boardOrigin.TransformPoint(new Vector3(i * cellSize, 0.02f, boardSize * cellSize));
            Gizmos.DrawLine(a, b);
            a = boardOrigin.TransformPoint(new Vector3(0, 0.02f, i * cellSize));
            b = boardOrigin.TransformPoint(new Vector3(boardSize * cellSize, 0.02f, i * cellSize));
            Gizmos.DrawLine(a, b);
        }
    }

        void ResetQueen()
    {
        if (queenRb != null)
        {
            if (!queenRb.isKinematic)
            {
                queenRb.linearVelocity = Vector3.zero;
                queenRb.angularVelocity = Vector3.zero;
            }
            queenRb.position = queenStartPos;
            queenRb.rotation = queenStartRot;
        }
        queen.SetPositionAndRotation(queenStartPos, queenStartRot);

        nextIndex = 0;
        lastConfirmed = new Vector2Int(-1, -1);
        candidate = new Vector2Int(-1, -1);
        timer = 0f;
    }
}