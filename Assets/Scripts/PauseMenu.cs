using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject rulesPanel;
    [SerializeField] GameObject controlsPanel;
    [SerializeField] string menuScene = "MainMenu";

    bool paused;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (paused) Resume(); else Pause();
        }
    }

    public void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        ShowPause();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        rulesPanel.SetActive(false);
        controlsPanel.SetActive(false);
    }

    public void ShowPause()
    {
        pausePanel.SetActive(true);
        rulesPanel.SetActive(false);
        controlsPanel.SetActive(false);
    }

    public void ShowRules()
    {
        pausePanel.SetActive(false);
        rulesPanel.SetActive(true);
    }

    public void ShowControls()
    {
        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}