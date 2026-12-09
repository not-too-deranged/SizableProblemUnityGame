using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public float playerYRotation;
}

public class SaveSystem : MonoBehaviour
{
    [SerializeField] Transform player;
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
        var data = new SaveData
        {
            playerPosition = player.position,
            playerYRotation = player.eulerAngles.y
        };
        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    public void Load()
    {
        if (!HasSave()) return;
        var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));

        playerController.enabled = false;
        player.position = data.playerPosition;
        player.rotation = Quaternion.Euler(0f, data.playerYRotation, 0f);
        playerController.enabled = true;
    }
}