using UnityEngine;

public static class CutsceneSettings
{
    private const string SeenKey = "CutsceneSeen";
    private const string ReplayKey = "CutsceneReplay"; // Old one-off replay setting, preserved for compatibility.
    private const string AlwaysPlayKey = "AT_IntroEveryMatch";

    public static bool Seen => PlayerPrefs.GetInt(SeenKey, 0) == 1;
    public static bool Replay => PlayerPrefs.GetInt(ReplayKey, 0) == 1;
    public static bool PlayEveryMatch => PlayerPrefs.GetInt(AlwaysPlayKey, 0) == 1;

    // Always show the intro for new players, then only if enabled in Settings.
    public static bool ShouldPlay => !Seen || Replay || PlayEveryMatch;
    public static bool CanSkip => Seen;

    public static void MarkFinished()
    {
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.SetInt(ReplayKey, 0);
        PlayerPrefs.Save();
    }

    public static void SetPlayEveryMatch(bool value)
    {
        PlayerPrefs.SetInt(AlwaysPlayKey, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetReplay(bool value)
    {
        PlayerPrefs.SetInt(ReplayKey, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey(SeenKey);
        PlayerPrefs.DeleteKey(ReplayKey);
        PlayerPrefs.DeleteKey(AlwaysPlayKey);
        PlayerPrefs.Save();
    }
}
