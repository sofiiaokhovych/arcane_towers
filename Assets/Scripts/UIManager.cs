using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Energy")]
    [SerializeField] private EnergySystem energy;
    [SerializeField] private Slider energyBar;
    [SerializeField] private TMP_Text energyText;

    [Header("Match")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text timerText;

    [Header("Result screen")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private string mainMenuSceneName = "Game Menu";

    [Header("Arena settings (drag objects from Canvas)")]
    [SerializeField] private Button settingsButton;
    [SerializeField] private GameObject settingsRoot;

    private void Start()
    {
        // Hide the settings panel on scene start. Its SettingsMenuUI component
        // handles pausing/resuming the match while the panel is open.
        if (settingsRoot != null)
            settingsRoot.SetActive(false);

        if (energy != null && energyBar != null)
            energyBar.maxValue = energy.MaxEnergy;

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (gameManager != null)
            gameManager.MatchEnded += ShowResult;

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartWithClick);

        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMainMenu);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.MatchEnded -= ShowResult;

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartWithClick);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(ReturnToMainMenu);

        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(OpenSettings);
    }

    private void Update()
    {
        if (energy != null)
        {
            if (energyBar != null)
                energyBar.value = energy.CurrentEnergy;
            if (energyText != null)
                energyText.text = Mathf.FloorToInt(energy.CurrentEnergy).ToString();
        }

        if (gameManager != null && timerText != null)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(gameManager.TimeLeft));
            timerText.text = $"{total / 60}:{total % 60:00}";
        }
    }

    private void ShowResult(MatchResult result)
    {
        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (resultText != null)
            resultText.text = result.ToString().ToUpperInvariant();
    }

    private void RestartWithClick()
    {
        AudioManager.Play(AudioManager.Instance != null ? AudioManager.Instance.uiClick : null, 0.7f);
        StartCoroutine(RestartAfterClick());
    }

    private IEnumerator RestartAfterClick()
    {
        // Works even when GameManager sets Time.timeScale = 0 at match end.
        yield return new WaitForSecondsRealtime(0.15f);
        if (gameManager != null)
            gameManager.Restart();
    }

    private void ReturnToMainMenu()
    {
        AudioManager.Play(AudioManager.Instance != null ? AudioManager.Instance.uiClick : null, 0.7f);
        StartCoroutine(ReturnToMenuAfterClick());
    }

    private IEnumerator ReturnToMenuAfterClick()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OpenSettings()
    {
        if (settingsRoot == null)
        {
            Debug.LogWarning("UIManager: assign Canvas/SettingsRoot in the Inspector.");
            return;
        }

        AudioManager.Play(AudioManager.Instance != null ? AudioManager.Instance.uiClick : null, 0.6f);
        settingsRoot.SetActive(true); // SettingsMenuUI.OnEnable() pauses Time.timeScale.
    }
}
