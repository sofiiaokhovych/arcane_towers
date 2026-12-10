using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameScene = "Arena";

    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private CutsceneController cutscene;
    [Header("Settings UI (created manually in Canvas)")]
    [SerializeField] private GameObject settingsRoot;

    private AsyncOperation arenaLoad;

    private void Start()
    {
        Time.timeScale = 1f;
        // Settings should be hidden on scene load, even if left visible in the editor.
        if (settingsRoot != null && settingsRoot.activeSelf)
            settingsRoot.SetActive(false);

        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);

        arenaLoad = SceneManager.LoadSceneAsync(gameScene);
        arenaLoad.allowSceneActivation = false;
        AudioManager.Instance?.MenuMusic(1f);
    }

    private void StartGame()
    {
        if (CutsceneSettings.ShouldPlay)
            cutscene.Begin(EnterGame);
        else
            EnterGame();
    }

    private void EnterGame()
    {
        // Starting the match has no button sound or artificial delay.
        Time.timeScale = 1f;
        if (arenaLoad != null)
            arenaLoad.allowSceneActivation = true;
        else
            SceneManager.LoadScene(gameScene);
    }

    private void OpenSettings()
    {
        AudioManager.Play(AudioManager.Instance?.uiClick, 0.7f);
        if (settingsRoot != null)
            settingsRoot.SetActive(true);
        else
            Debug.LogWarning("Assign SettingsRoot to MainMenu in the Inspector.");
    }

    public void PlayCutscenePreview()
    {
        if (cutscene == null) return;
        if (settingsRoot != null) settingsRoot.SetActive(false);

        cutscene.Begin(() =>
        {
            cutscene.gameObject.SetActive(false);
            if (settingsRoot != null) settingsRoot.SetActive(true);
        }, true);
    }

    private void QuitGame()
    {
        // Quitting the game has no button sound or artificial delay.
        Time.timeScale = 1f;
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }

    [ContextMenu("Reset Cutscene Progress")]
    private void ResetProgress()
    {
        CutsceneSettings.ResetAll();
    }

    [ContextMenu("Enable Cutscene Replay")]
    private void EnableReplay()
    {
        CutsceneSettings.SetReplay(true);
    }
}
