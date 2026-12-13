using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openTime = 1.5f;
    [SerializeField] private float winDelay = 2f;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private int requiredItemId = -1; // -1 = no item needed

    private bool playerNear;
    private bool opened;

    void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) playerNear = true; }
    void OnTriggerExit(Collider other)  { if (other.CompareTag("Player")) playerNear = false; }

    void Update()
    {
        if (opened || !playerNear) return;
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            TryOpen();
    }

    void TryOpen()
    {
        if (requiredItemId >= 0)
        {
            if (!Inventory.Instance.Has(requiredItemId))
            {
                Inventory.Instance.ShowMessage("The door is locked");
                return;
            }
            Inventory.Instance.Use(requiredItemId);
        }
        opened = true;
        StartCoroutine(OpenAndWin());
    }

    IEnumerator OpenAndWin()
    {
        Quaternion from = transform.rotation;
        Quaternion to = from * Quaternion.Euler(0f, openAngle, 0f);

        for (float t = 0; t < openTime; t += Time.deltaTime)
        {
            transform.rotation = Quaternion.Slerp(from, to, t / openTime);
            yield return null;
        }
        transform.rotation = to;

        yield return new WaitForSeconds(winDelay);

        winScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }
}  