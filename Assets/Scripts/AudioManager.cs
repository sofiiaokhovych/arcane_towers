using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MusicVolumeKey = "AT_MusicVolume";
    private const string SfxVolumeKey = "AT_SfxVolume";
    private const string MusicMutedKey = "AT_MusicMuted";
    private const string SfxMutedKey = "AT_SfxMuted";

    [Header("Music")]
    public AudioClip battleMusic;
    public AudioClip lastMinuteMusic;
    public AudioClip victoryJingle;
    public AudioClip defeatJingle;
    public AudioClip menuMusic;

    [Header("Sounds")]
    public AudioClip footstep;
    public AudioClip cardPick;
    public AudioClip uiClick;
    public AudioClip mainMenuClick; // Used only by Start and Quit.
    public AudioClip towerDestroyed;
    public AudioClip unitSpawn;
    public AudioClip fireSpell;
    public AudioClip healSpell;

    [SerializeField] private int voices = 16;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
    [SerializeField] private float minInterval = 0.05f;

    public float MusicVolume => musicVolume;
    public float SfxVolume => sfxVolume;
    public bool MusicMuted { get; private set; }
    public bool SfxMuted { get; private set; }

    private AudioSource musicSource;
    private AudioSource[] sfxSources;
    private Coroutine musicRoutine;
    private float musicFadeLevel = 1f;
    private float musicDuckFactor = 1f;
    private readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();
    private readonly Dictionary<AudioSource, float> sfxGains = new Dictionary<AudioSource, float>();

    private void Awake()
    {
        Instance = this;
        musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, musicVolume));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, sfxVolume));
        MusicMuted = PlayerPrefs.GetInt(MusicMutedKey, 0) == 1;
        SfxMuted = PlayerPrefs.GetInt(SfxMutedKey, 0) == 1;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        ApplyMusicVolume();

        sfxSources = new AudioSource[Mathf.Max(1, voices)];
        for (int i = 0; i < sfxSources.Length; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.mute = SfxMuted;
            sfxSources[i] = source;
            sfxGains[source] = 1f;
        }
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
        PlayerPrefs.Save();
        ApplyMusicVolume();
    }

    public void SetSfxVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
        PlayerPrefs.Save();
        ApplySfxVolume();
    }

    public void SetMusicMuted(bool muted)
    {
        MusicMuted = muted;
        PlayerPrefs.SetInt(MusicMutedKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusicVolume();
    }

    public void SetSfxMuted(bool muted)
    {
        SfxMuted = muted;
        PlayerPrefs.SetInt(SfxMutedKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        ApplySfxVolume();
    }

    private void ApplyMusicVolume()
    {
        if (musicSource != null)
            musicSource.volume = musicFadeLevel * musicVolume * musicDuckFactor * (MusicMuted ? 0f : 1f);
    }

    private void ApplySfxVolume()
    {
        if (sfxSources == null) return;
        foreach (AudioSource source in sfxSources)
        {
            source.mute = SfxMuted;
            source.volume = sfxGains[source] * sfxVolume;
        }
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (Instance != null)
            Instance.PlaySfx(clip, volume, true);
    }

    public void PlaySfx(AudioClip clip, float volume = 1f, bool varyPitch = true)
    {
        if (clip == null || SfxMuted) return;

        if (lastPlayed.TryGetValue(clip, out float last) && Time.unscaledTime - last < minInterval)
            return;

        lastPlayed[clip] = Time.unscaledTime;
        AudioSource source = FreeSource();
        source.pitch = varyPitch ? Random.Range(0.95f, 1.05f) : 1f;
        sfxGains[source] = Mathf.Clamp01(volume);
        source.mute = false;
        source.volume = sfxGains[source] * sfxVolume;
        source.clip = clip;
        source.Play();
    }

    private AudioSource FreeSource()
    {
        foreach (AudioSource source in sfxSources)
            if (!source.isPlaying) return source;
        return sfxSources[0];
    }

    public void PlayMusic(AudioClip clip, float fadeIn = 0.5f)
    {
        if (musicRoutine != null)
            StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(SwitchMusic(clip, fadeIn));
    }

    private IEnumerator SwitchMusic(AudioClip clip, float fadeIn)
    {
        const float fadeOut = 0.5f;
        float start = musicFadeLevel;

        if (musicSource.isPlaying)
        {
            for (float t = 0f; t < fadeOut; t += Time.unscaledDeltaTime)
            {
                musicFadeLevel = Mathf.Lerp(start, 0f, t / fadeOut);
                ApplyMusicVolume();
                yield return null;
            }
        }

        musicSource.Stop();
        musicFadeLevel = 0f;
        ApplyMusicVolume();

        if (clip == null)
        {
            musicRoutine = null;
            yield break;
        }

        musicSource.clip = clip;
        musicSource.Play();
        for (float t = 0f; t < fadeIn; t += Time.unscaledDeltaTime)
        {
            musicFadeLevel = Mathf.Lerp(0f, 1f, t / Mathf.Max(fadeIn, 0.001f));
            ApplyMusicVolume();
            yield return null;
        }
        musicFadeLevel = 1f;
        ApplyMusicVolume();
        musicRoutine = null;
    }

    public void BattleMusic() { PlayMusic(battleMusic); }
    public void LastMinuteMusic() { PlayMusic(lastMinuteMusic); }
    public void StopMusic() { PlayMusic(null); }

    public void PlayResult(MatchResult result)
    {
        if (result == MatchResult.Victory) PlaySfx(victoryJingle, 1f, false);
        else if (result == MatchResult.Defeat) PlaySfx(defeatJingle, 1f, false);
    }

    public void DuckMusic(float factor)
    {
        musicDuckFactor = Mathf.Clamp01(factor);
        ApplyMusicVolume();
    }

    public void MenuMusic(float fadeIn = 1f) { PlayMusic(menuMusic, fadeIn); }
}
