using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public static bool loadOnStart;

    [SerializeField] string gameScene = "Game";
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject rulesPanel;
    [SerializeField] GameObject controlsPanel;

    public void Play()
    {
        loadOnStart = false;
        SceneManager.LoadScene(gameScene);
    }

    public void Continue()
    {
        loadOnStart = true;
        SceneManager.LoadScene(gameScene);
    }

    public void ShowMain()     { Show(mainPanel); }
    public void ShowRules()    { Show(rulesPanel); }
    public void ShowControls() { Show(controlsPanel); }

    void Show(GameObject target)
    {
        mainPanel.SetActive(target == mainPanel);
        rulesPanel.SetActive(target == rulesPanel);
        controlsPanel.SetActive(target == controlsPanel);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}