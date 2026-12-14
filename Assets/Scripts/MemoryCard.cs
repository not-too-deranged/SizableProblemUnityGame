using System.Collections;
using UnityEngine;

public class MemoryCard : MonoBehaviour
{
    public int pairId;
    [SerializeField] private Transform visual;
    [SerializeField] private float flipTime = 0.3f;
    [SerializeField] private MemoryGame game;
    [SerializeField] private Vector3 flipAxis = new Vector3(1f, 0f, 0f);

    public bool FaceUp { get; private set; }
    public bool Locked { get; set; }

    public void OnGrabbed()
    {
        if (!FaceUp && !Locked)
            game.CardGrabbed(this);
    }

    public void Flip(bool up)
    {
        FaceUp = up;
        StopAllCoroutines();
        StartCoroutine(FlipRoutine(up ? Quaternion.AngleAxis(180f, flipAxis.normalized) : Quaternion.identity));
    }

    IEnumerator FlipRoutine(Quaternion target)
    {
        Quaternion from = visual.localRotation;
        for (float t = 0; t < flipTime; t += Time.deltaTime)
        {
            visual.localRotation = Quaternion.Slerp(from, target, t / flipTime);
            yield return null;
        }
        visual.localRotation = target;
    }
}