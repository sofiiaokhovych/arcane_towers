using UnityEngine;
using System.Collections.Generic;

public class AIController : MonoBehaviour
{
    [SerializeField] private CardSystem cards;
    [SerializeField] private EnergySystem energy;
    [SerializeField] private UnitSpawner spawner;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SpellCaster caster;

    [SerializeField] private Transform leftSpawn;
    [SerializeField] private Transform rightSpawn;

    [SerializeField] private float thinkInterval = 2f;
    [SerializeField] private float threatLineZ = 0f;
    [SerializeField] private float rangedThreshold = 3f;

    private float timer;

    private int LaneOf(Vector3 position)
    {
        return position.x < 0f ? 0 : 1;
    }

    private Transform SpawnFor(int lane)
    {
        return lane == 0 ? leftSpawn : rightSpawn;
    }

    private void Scan(int[] ground, int[] air, int[] frontline)
    {
        ground[0] = 0; ground[1] = 0;
        air[0] = 0; air[1] = 0;
        frontline[0] = 0; frontline[1] = 0;

        foreach (Unit u in FindObjectsByType<Unit>(FindObjectsSortMode.None))
        {
            if (u.Data == null) continue;

            int lane = LaneOf(u.transform.position);

            if (u.Team == Team.Enemy)
            {
                if (!u.Data.isFlying && u.Data.attackRange < rangedThreshold)
                    frontline[lane]++;

                continue;
            }

            if (u.transform.position.z < threatLineZ) continue;

            if (u.Data.isFlying) air[lane]++;
            else ground[lane]++;
        }
    }

    private int WeakestLane()
    {
        float[] hp = { -1f, -1f };

        foreach (Tower t in FindObjectsByType<Tower>(FindObjectsSortMode.None))
        {
            if (t.Team != Team.Player || t.IsMainFortress || t.Health.IsDead) continue;

            hp[LaneOf(t.transform.position)] = t.Health.CurrentHealth;
        }

        return hp[0] <= hp[1] ? 0 : 1;
    }

    private void Update()
    {
        if (gameManager.State != MatchState.Playing) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = thinkInterval;
        Think();
    }

    private void Think()
    {
        if (TryPlaySpell()) return;

        int[] ground = new int[2];
        int[] air = new int[2];
        int[] frontline = new int[2];
        Scan(ground, air, frontline);

        int threat0 = ground[0] + air[0];
        int threat1 = ground[1] + air[1];
        bool defending = threat0 + threat1 > 0;

        int lane = defending ? (threat0 >= threat1 ? 0 : 1) : WeakestLane();

        List<int> options = BuildOptions(true, defending, lane, air, frontline);

        if (options.Count == 0 && energy.CurrentEnergy >= energy.MaxEnergy - 0.5f)
            options = BuildOptions(false, defending, lane, air, frontline);

        if (options.Count == 0) return;

        int index = options[Random.Range(0, options.Count)];
        UnitData chosen = (UnitData)cards.GetHandCard(index);

        Vector3 spawnPoint = SpawnFor(lane).position;
        if (chosen.attackRange >= rangedThreshold)
            spawnPoint += new Vector3(0f, 0f, 1.5f);

        string mode = defending ? "захист" : "атака";
        Debug.Log($"Бот: {mode}, дорога {lane}, карта {chosen.displayName}");

        spawner.Spawn(chosen, spawnPoint);
        energy.TrySpend(chosen.cost);
        cards.CycleCard(index);
    }

    private float SpellValue(SpellData spell, Unit u)
    {
        float current = u.Health.CurrentHealth;
        if (current <= 0f) return 0f;

        if (spell.type == SpellType.Damage)
            return u.Data.cost * Mathf.Min(1f, spell.amount / current);

        float missing = u.Health.MaxHealth - current;
        return u.Data.cost * Mathf.Min(missing, spell.amount) / u.Health.MaxHealth;
    }

    private bool FindSpellTarget(SpellData spell, out Vector3 point)
    {
        point = Vector3.zero;

        Team targetTeam = spell.type == SpellType.Damage ? Team.Player : Team.Enemy;
        Unit[] units = FindObjectsByType<Unit>(FindObjectsSortMode.None);

        float bestValue = 0f;

        foreach (Unit center in units)
        {
            if (center.Team != targetTeam || center.Data == null) continue;

            float value = 0f;

            foreach (Unit u in units)
            {
                if (u.Team != targetTeam || u.Data == null) continue;
                if (Vector3.Distance(center.transform.position, u.transform.position) > spell.radius) continue;

                value += SpellValue(spell, u);
            }

            if (value > bestValue)
            {
                bestValue = value;
                point = center.transform.position;
            }
        }

        float needed = spell.type == SpellType.Damage ? spell.cost : spell.cost * 0.6f;
        return bestValue >= needed;
    }

    private bool TryPlaySpell()
    {
        for (int i = 0; i < cards.HandCount; i++)
        {
            SpellData spell = cards.GetHandCard(i) as SpellData;

            if (spell == null) continue;
            if (!FindSpellTarget(spell, out Vector3 point)) continue;

            if (!energy.CanSpend(spell.cost))
            {
                Debug.Log($"Бот копить енергію на {spell.displayName}");
                return true;
            }

            Debug.Log($"Бот кидає {spell.displayName}");

            caster.Cast(spell, point, Team.Enemy);
            energy.TrySpend(spell.cost);
            cards.CycleCard(i);
            return true;
        }

        return false;
    }

    private bool IsAllowed(UnitData unit, bool defending, int lane, int[] air, int[] frontline)
    {
        bool ranged = unit.attackRange >= rangedThreshold;

        if (defending)
        {
            if (unit.attacksOnlyBuildings) return false;
            if (air[lane] > 0 && !unit.attacksAir) return false;
            if (air[lane] > 0) return true;
        }

        if (ranged && frontline[lane] == 0) return false;

        return true;
    }
    private List<int> BuildOptions(bool strict, bool defending, int lane, int[] air, int[] frontline)
    {
        List<int> result = new List<int>();

        for (int i = 0; i < cards.HandCount; i++)
        {
            UnitData unit = cards.GetHandCard(i) as UnitData;

            if (unit == null) continue;
            if (!energy.CanSpend(unit.cost)) continue;
            if (strict && !IsAllowed(unit, defending, lane, air, frontline)) continue;

            result.Add(i);
        }

        return result;
    }
}
