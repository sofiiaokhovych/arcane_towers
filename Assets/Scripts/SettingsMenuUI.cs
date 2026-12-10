using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Attach to your manually created Canvas/SettingsRoot object.
// This class DOES NOT create UI elements; assign them in the Inspector.
public class SettingsMenuUI : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;

    [Header("ON / OFF Buttons")]
    [SerializeField] private Button musicToggleButton;
    [SerializeField] private Button soundToggleButton;
    [SerializeField] private Button introToggleButton;

    [Header("ON / OFF Labels (TMP Text)")]
    [SerializeField] private TMP_Text musicStateText;
    [SerializeField] private TMP_Text soundStateText;
    [SerializeField] private TMP_Text introStateText;

    [Header("Navigation Buttons")]
    [SerializeField] private Button watchIntroButton;
    [SerializeField] private Button backButton;

    [Header("Reference to MainMenu")]
    [SerializeField] private MainMenu mainMenu;

    // Remember any existing time scale so this window does not unpause another system.
    private float previousTimeScale = 1f;
    private bool pauseApplied;

    private void Awake()
    {
        if (musicSlider != null)
        {
            ConfigureSlider(musicSlider);
            musicSlider.onValueChanged.AddListener(ChangeMusicVolume);
        }
        if (soundSlider != null)
        {
            ConfigureSlider(soundSlider);
            soundSlider.onValueChanged.AddListener(ChangeSoundVolume);
        }

        if (musicToggleButton != null) musicToggleButton.onClick.AddListener(ToggleMusic);
        if (soundToggleButton != null) soundToggleButton.onClick.AddListener(ToggleSounds);
        if (introToggleButton != null) introToggleButton.onClick.AddListener(ToggleIntro);
        if (watchIntroButton != null) watchIntroButton.onClick.AddListener(WatchIntro);
        if (backButton != null) backButton.onClick.AddListener(CloseSettings);
    }

    private static void ConfigureSlider(Slider slider)
    {
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    private void OnEnable()
    {
        if (Application.isPlaying)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            pauseApplied = true;
        }
        RefreshUI();
    }

    private void OnDisable()
    {
        if (pauseApplied)
        {
            Time.timeScale = previousTimeScale;
            pauseApplied = false;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) CloseSettings();
    }

    private void ChangeMusicVolume(float value)
    {
        AudioManager.Instance?.SetMusicVolume(value);
    }

    private void ChangeSoundVolume(float value)
    {
        AudioManager.Instance?.SetSfxVolume(value);
    }

    private void ToggleMusic()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null) return;

        PlayUIClick();
        audio.SetMusicMuted(!audio.MusicMuted);
        RefreshUI();
    }

    private void ToggleSounds()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null) return;

        // Click before muting, or after unmuting, so feedback remains audible.
        bool switchingOn = audio.SfxMuted;
        if (!switchingOn) PlayUIClick();
        audio.SetSfxMuted(!audio.SfxMuted);
        if (switchingOn) PlayUIClick();
        RefreshUI();
    }

    private void ToggleIntro()
    {
        PlayUIClick();
        CutsceneSettings.SetPlayEveryMatch(!CutsceneSettings.PlayEveryMatch);
        RefreshUI();
    }

    private void WatchIntro()
    {
        PlayUIClick();
        if (mainMenu != null)
            mainMenu.PlayCutscenePreview();
        else
            Debug.LogWarning("SettingsMenuUI: Assign MainMenu in the Inspector.");
    }

    private void CloseSettings()
    {
        PlayUIClick();
        gameObject.SetActive(false);
    }

    private static void PlayUIClick()
    {
        AudioManager.Play(AudioManager.Instance != null ? AudioManager.Instance.uiClick : null, 0.6f);
    }

    private void RefreshUI()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio != null)
        {
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(audio.MusicVolume);
            if (soundSlider != null) soundSlider.SetValueWithoutNotify(audio.SfxVolume);
            if (musicStateText != null) musicStateText.text = audio.MusicMuted ? "OFF" : "ON";
            if (soundStateText != null) soundStateText.text = audio.SfxMuted ? "OFF" : "ON";
        }
        if (introStateText != null)
            introStateText.text = CutsceneSettings.PlayEveryMatch ? "ON" : "OFF";
    }
}
