using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum MatchState
{
    Playing,
    Ended
}

public enum MatchResult
{
    Victory,
    Defeat,
    Draw
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private float matchDuration = 240f;

    [SerializeField] private EnergySystem[] energies;
    [SerializeField] private float lastMinuteThreshold = 60f;

    private bool doubleEnergyOn;

    private float timeLeft;

    public MatchState State { get; private set; }
    public float TimeLeft => timeLeft;

    [SerializeField] private Tower[] towers;

    private int playerTowersLost;
    private int enemyTowersLost;

    public MatchResult Result { get; private set; }
    public event System.Action<MatchResult> MatchEnded;

    [SerializeField] private float endDelay = 2.5f;

    private void Start()
    {
        timeLeft = matchDuration;
        State = MatchState.Playing;
        AudioManager.Instance?.BattleMusic();

        foreach (Tower t in towers)
            t.Health.Died += OnTowerDied;
    }

    private void Update()
    {
        if (State != MatchState.Playing) return;

        timeLeft -= Time.deltaTime;

        if (!doubleEnergyOn && timeLeft <= lastMinuteThreshold)
        {
            doubleEnergyOn = true;
            AudioManager.Instance?.LastMinuteMusic();

            foreach (EnergySystem e in energies)
                e.SetRegenMultiplier(2f);

            Debug.Log("Остання хвилина: енергія x2");
        }

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndByTime();
        }
    }

    private void OnTowerDied(Health h)
    {
        if (State != MatchState.Playing) return;

        Tower tower = h.GetComponent<Tower>();

        if (tower.IsMainFortress)
        {
            EndMatch(
                tower.Team == Team.Enemy
                    ? MatchResult.Victory
                    : MatchResult.Defeat,
                true
            );
            return;
        }

        if (tower.Team == Team.Player) playerTowersLost++;
        else enemyTowersLost++;
    }

    private void EndMatch(MatchResult result, bool mainFortressDestroyed = false)
    {
        if (State == MatchState.Ended) return;

        State = MatchState.Ended;
        Result = result;

        AudioManager.Instance?.DuckMusic(0.35f);

        if (mainFortressDestroyed)
            Time.timeScale = 0f;

        StartCoroutine(FinishRoutine(result, mainFortressDestroyed));
    }

    private IEnumerator FinishRoutine(MatchResult result, bool mainFortressDestroyed)
    {
        if (mainFortressDestroyed)
        {
            yield return new WaitForSecondsRealtime(endDelay);
        }
        else
        {
            yield return new WaitForSeconds(endDelay);
        }

        AudioManager.Instance?.MenuMusic(4f);
        AudioManager.Instance?.PlayResult(result);

        Debug.Log("Результат: " + result);

        Time.timeScale = 0f;
        MatchEnded?.Invoke(result);
    }

    private void EndByTime()
    {
        if (enemyTowersLost > playerTowersLost)
        {
            EndMatch(MatchResult.Victory);
            return;
        }

        if (enemyTowersLost < playerTowersLost)
        {
            EndMatch(MatchResult.Defeat);
            return;
        }

        float playerHp = 0f;
        float enemyHp = 0f;

        foreach (Tower t in towers)
        {
            if (t == null || t.Health.IsDead) continue;

            if (t.Team == Team.Player) playerHp += t.Health.CurrentHealth;
            else enemyHp += t.Health.CurrentHealth;
        }

        if (playerHp > enemyHp) EndMatch(MatchResult.Victory);
        else if (playerHp < enemyHp) EndMatch(MatchResult.Defeat);
        else EndMatch(MatchResult.Draw);
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
