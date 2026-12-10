using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class CutsceneController : MonoBehaviour
{
    [System.Serializable]
    public class Slide
    {
        public Sprite image;
        [TextArea(2, 6)] public string text;
        public float holdTime = 2f;
    }

    [SerializeField] private Slide[] slides;
    [SerializeField] private Image picture;
    [SerializeField] private TMP_Text storyText;
    [SerializeField] private Image fader;
    [SerializeField] private Button skipButton;
    [SerializeField] private float charsPerSecond = 30f;
    [SerializeField] private float fadeTime = 0.5f;

    private bool skipRequested;

    public void Begin(System.Action onFinished, bool isPreview = false)
    {
        StopAllCoroutines();
        skipRequested = false;
        gameObject.SetActive(true);

        Color c = fader.color;
        c.a = 1f;
        fader.color = c;

        skipButton.gameObject.SetActive(CutsceneSettings.CanSkip || isPreview);
        skipButton.onClick.RemoveAllListeners();
        skipButton.onClick.AddListener(() =>
        {
            AudioManager.Play(AudioManager.Instance?.uiClick, 0.7f);
            skipRequested = true;
        });

        StartCoroutine(PlayAll(onFinished, isPreview));
    }

    private IEnumerator PlayAll(System.Action onFinished, bool isPreview)
    {
        foreach (Slide slide in slides)
            yield return PlaySlide(slide);

        // Preview is not a real first playthrough: do not change Seen/Replay.
        if (!isPreview)
            CutsceneSettings.MarkFinished();
        onFinished?.Invoke();
    }
    
    private IEnumerator PlaySlide(Slide slide)
    {
        skipRequested = false;

        picture.sprite = slide.image;
        storyText.text = slide.text;
        storyText.maxVisibleCharacters = 0;
        storyText.ForceMeshUpdate();

        yield return Fade(1f, 0f);

        int total = storyText.textInfo.characterCount;
        float shown = 0f;

        while (shown < total && !skipRequested)
        {
            shown += charsPerSecond * Time.deltaTime;
            storyText.maxVisibleCharacters = Mathf.FloorToInt(shown);
            yield return null;
        }

        storyText.maxVisibleCharacters = total;

        float wait = 0f;

        while (wait < slide.holdTime && !skipRequested)
        {
            wait += Time.deltaTime;
            yield return null;
        }

        yield return Fade(0f, 1f);
    }
    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;

        while (t < fadeTime)
        {
            t += Time.deltaTime;

            Color c = fader.color;
            c.a = Mathf.Lerp(from, to, t / fadeTime);
            fader.color = c;

            yield return null;
        }
    }
}
