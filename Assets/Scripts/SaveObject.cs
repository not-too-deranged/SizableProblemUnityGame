using UnityEngine;

public class SavedObject : MonoBehaviour
{
    public string Id
    {
        get
        {
            string path = name;
            Transform t = transform.parent;
            while (t != null) { path = t.name + "/" + path; t = t.parent; }
            return path;
        }
    }
}