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

    private Coroutine messageRoutine;

    private bool[] granted;
    private bool[] used;

    public event System.Action<int> ItemUsed;

    void Awake()
    {
        Instance = this;
        granted = new bool[slots.Length];
        used = new bool[slots.Length];
        foreach (var s in slots) s.SetActive(false);
        messageGroup.alpha = 0f;
    }

  
    public bool Grant(int id)
    {
        Debug.Log("Grant called for item " + id + ", already granted: " + granted[id]);
        if (granted[id]) return false; 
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
        ItemUsed?.Invoke(id);
        return true;
    }

    public void OnSlotClicked(int id) { Use(id); }

    public void ShowMessage(string msg)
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