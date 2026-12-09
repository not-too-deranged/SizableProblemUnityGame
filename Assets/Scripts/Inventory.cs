using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel; 
    [SerializeField] private Key toggleKey = Key.I;
    private bool isOpen;

    void Start() { SetOpen(false); }

    

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
            SetOpen(!isOpen);
    }

    public void SetOpen(bool open)
    {
        isOpen = open;
        inventoryPanel.SetActive(open);
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
        Time.timeScale = open ? 0f : 1f; // optional: pause the game
    }
    public static Inventory Instance;

    [SerializeField] private GameObject[] slots = new GameObject[10];
    [SerializeField] private string[] itemNames = new string[10];
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private CanvasGroup messageGroup;
    [SerializeField] private float messageDuration = 2.5f;
    [SerializeField] private float fadeTime = 0.5f;

    private bool[] granted = new bool[10]; // ever received
    private bool[] used = new bool[10];
    private Coroutine messageRoutine;

    void Awake()
    {
        Instance = this;
        foreach (var s in slots) s.SetActive(false);
        messageGroup.alpha = 0f;
    }

    // Called when a puzzle is completed
    public bool Grant(int id)
    {
        if (granted[id]) return false; // can never be received twice
        granted[id] = true;
        slots[id].SetActive(true);
        ShowMessage("Received " + itemNames[id]);
        return true;
    }

    public bool Has(int id) => granted[id] && !used[id];

    public bool Use(int id)
    {
        if (!Has(id)) return false;
        used[id] = true;
        slots[id].SetActive(false);
        return true;
    }

    // Optional: hook to a slot's Button OnClick
    public void OnSlotClicked(int id) { Use(id); }

    private void ShowMessage(string msg)
    {
        messageText.text = msg;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine());
    }

    private IEnumerator MessageRoutine()
    {
        messageGroup.alpha = 1f;
        yield return new WaitForSeconds(messageDuration);
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            messageGroup.alpha = 1f - t / fadeTime;
            yield return null;
        }
        messageGroup.alpha = 0f;
    }
}