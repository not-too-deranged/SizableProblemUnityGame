using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ObjectState
{
    public string id;
    public Vector3 position;
    public Quaternion rotation;
}

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public float playerYRotation;
    public bool[] granted;
    public bool[] used;
    public List<ObjectState> objects = new List<ObjectState>();
}

public class SaveSystem : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] TMP_Text saveMessage;

    CharacterController playerController;

    string FilePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    void Awake()
    {
        playerController = player.GetComponent<CharacterController>();
    }

    void Start()
    {
        if (MainMenu.loadOnStart)
        {
            MainMenu.loadOnStart = false;
            Load();
        }
    }

    public bool HasSave() => File.Exists(FilePath);

    public void Save()
    {
        try
        {
            var data = new SaveData
            {
                playerPosition = player.position,
                playerYRotation = player.eulerAngles.y
            };

            if (Inventory.Instance != null)
            {
                data.granted = Inventory.Instance.GetGranted();
                data.used = Inventory.Instance.GetUsed();
            }

            foreach (var so in FindObjectsByType<SavedObject>())
            {
                data.objects.Add(new ObjectState
                {
                    id = so.Id,
                    position = so.transform.position,
                    rotation = so.transform.rotation
                });
            }

            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
            ShowMessage("Game saved");
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
            ShowMessage("Save failed");
        }
    }

    public void Load()
    {
        if (!HasSave()) return;
        var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));

        if (playerController != null) playerController.enabled = false;
        player.position = data.playerPosition;
        player.rotation = Quaternion.Euler(0f, data.playerYRotation, 0f);
        if (playerController != null) playerController.enabled = true;

        if (Inventory.Instance != null && data.granted != null && data.used != null)
            Inventory.Instance.SetState(data.granted, data.used);

        foreach (var so in FindObjectsByType<SavedObject>())
        {
            foreach (var s in data.objects)
            {
                if (s.id != so.Id) continue;

                var agent = so.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (agent != null) agent.Warp(s.position);
                else so.transform.position = s.position;
                so.transform.rotation = s.rotation;

                Rigidbody rb = so.GetComponent<Rigidbody>();
                if (rb != null) rb.Sleep();
                break;
            }
        }
        Physics.SyncTransforms();
    }

    void ShowMessage(string text)
    {
        StopAllCoroutines();
        StartCoroutine(MessageRoutine(text));
    }

    IEnumerator MessageRoutine(string text)
    {
        saveMessage.text = text;
        saveMessage.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(2f);
        saveMessage.gameObject.SetActive(false);
    }
}