using UnityEngine;
using UnityEngine.InputSystem;

public class ResetManager : MonoBehaviour
{
    FreezableProp[] props;

    void Start()
    {
        props = FindObjectsByType<FreezableProp>();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetAll();
        }
    }

    public void ResetAll()
    {
        foreach (var p in props)
        {
            p.ResetProp();
        }
    }
}