using UnityEngine;

public class Beaker : MonoBehaviour
{
    public int correctSpotIndex;   // which spot this beaker belongs on
    [HideInInspector] public int currentSpotIndex;

    private Renderer rend;
    private Color baseColor;

    void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        if (rend != null) baseColor = rend.material.color;
    }

    public void SetHighlight(bool on)
    {
        if (rend != null)
            rend.material.color = on ? Color.yellow : baseColor;
    }
}