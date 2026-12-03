using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    public Camera[] cameras;
    private int current = 0;

    void Start() { SetActiveCamera(0); }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.cKey.wasPressedThisFrame)
            SetActiveCamera((current + 1) % cameras.Length);
        if (kb.digit1Key.wasPressedThisFrame) SetActiveCamera(0);
        if (kb.digit2Key.wasPressedThisFrame) SetActiveCamera(1);
        if (kb.digit3Key.wasPressedThisFrame) SetActiveCamera(2);
    }

    void SetActiveCamera(int index)
    {
        if (index < 0 || index >= cameras.Length) return;
        current = index;
        for (int i = 0; i < cameras.Length; i++)
            cameras[i].gameObject.SetActive(i == index);
    }
}