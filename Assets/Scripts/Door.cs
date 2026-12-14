using System.Collections;
using UnityEngine;

public interface IInteractable
{
    void Interact(Transform user);
}

public class Door : MonoBehaviour, IInteractable
{
    public enum Axis { X, Y, Z }

    [Header("Door Settings")]
    public Axis rotationAxis = Axis.Y;
    public float openAngle = 90f;
    public float speed = 4f;
    public bool locked = false;
    public bool swingAwayFromPlayer = true;

    [Header("Win Screen")]
    public bool triggersWin = true;
    public GameObject winScreen;
    public float winDelay = 2f;
    public bool pauseGameOnWin = true;

    private bool isOpen;
    private bool winShown;
    private Quaternion closedRot;
    private Quaternion openRot;

    Vector3 AxisVector()
    {
        switch (rotationAxis)
        {
            case Axis.X: return Vector3.right;
            case Axis.Z: return Vector3.forward;
            default:     return Vector3.up;
        }
    }

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.AngleAxis(openAngle, AxisVector());
        if (winScreen != null) winScreen.SetActive(false);
    }

    public void Interact(Transform user)
    {
        if (locked) return;

        if (!isOpen)
        {
            float side = 1f;
            if (swingAwayFromPlayer)
                side = Vector3.Dot(transform.forward, user.position - transform.position) >= 0f ? -1f : 1f;
            openRot = closedRot * Quaternion.AngleAxis(openAngle * side, AxisVector());

            if (triggersWin && !winShown)
            {
                winShown = true;
                StartCoroutine(ShowWinScreen());
            }
        }

        isOpen = !isOpen;
    }

    IEnumerator ShowWinScreen()
    {
        yield return new WaitForSeconds(winDelay);
        if (winScreen != null) winScreen.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (pauseGameOnWin) Time.timeScale = 0f;
    }

    void Update()
    {
        Quaternion target = isOpen ? openRot : closedRot;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, speed * Time.deltaTime);
    }
}