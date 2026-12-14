using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Key toggleKey = Key.I;

    [SerializeField] private GameObject[] slots = new GameObject[10];
    [SerializeField] private string[] itemNames = new string[10];

    [SerializeField] private TMP_Text messageText;
    [SerializeField] private CanvasGroup messageGroup;
    [SerializeField] private float messageDuration = 2.5f;
    [SerializeField] private float fadeTime = 0.5f;

    private bool isOpen;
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
        Time.timeScale = open ? 0f : 1f;
    }

    public bool Grant(int id)
    {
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

    public bool[] GetGranted() { return (bool[])granted.Clone(); }
    public bool[] GetUsed()    { return (bool[])used.Clone(); }

    public void SetState(bool[] g, bool[] u)
    {
        for (int i = 0; i < granted.Length && i < g.Length && i < u.Length; i++)
        {
            granted[i] = g[i];
            used[i] = u[i];
            slots[i].SetActive(granted[i] && !used[i]);
        }
    }

    public void ShowMessage(string msg)
    {
        messageText.text = msg;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine());
    }

    private IEnumerator MessageRoutine()
    {
        messageGroup.alpha = 1f;
        yield return new WaitForSecondsRealtime(messageDuration);
        for (float t = 0; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            messageGroup.alpha = 1f - t / fadeTime;
            yield return null;
        }
        messageGroup.alpha = 0f;
    }
}