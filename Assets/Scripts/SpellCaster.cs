using UnityEngine;

using System.Collections.Generic;

public class SpellCaster : MonoBehaviour
{
    public void Cast(SpellData spell, Vector3 point, Team casterTeam)
    {
        AudioManager audio = AudioManager.Instance;
        if (audio != null)
        {
            AudioClip clip = spell.type == SpellType.Damage ? audio.fireSpell : audio.healSpell;
            audio.PlaySfx(clip, 0.7f);
        }
        SpawnEffect(spell, point, casterTeam);
        Collider[] hits = Physics.OverlapSphere(point, spell.radius);
        HashSet<Targetable> affected = new HashSet<Targetable>();

        foreach (Collider hit in hits)
        {
            Targetable t = hit.GetComponentInParent<Targetable>();

            if (t == null) continue;
            if (t.Health.IsDead) continue;
            if (!affected.Add(t)) continue;

            if (spell.type == SpellType.Damage)
            {
                if (t.Team == casterTeam) continue;
                t.Health.TakeDamage(spell.amount);
            }
            else
            {
                if (t.Team != casterTeam) continue;
                if (t.IsBuilding) continue;
                t.Health.Heal(spell.amount);
            }
        }
    }

    [SerializeField] private SpellData testSpell;
    [SerializeField] private Team testTeam;

    [SerializeField] private Faction playerFaction = Faction.Undead;
    [SerializeField] private Faction enemyFaction = Faction.Human;

    [ContextMenu("Test Cast")]
    private void TestCast()
    {
        Cast(testSpell, transform.position, testTeam);
    }

    private void OnDrawGizmosSelected()
    {
        if (testSpell == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, testSpell.radius);
    }

    private void SpawnEffect(SpellData spell, Vector3 point, Team casterTeam)
    {
        Faction faction = casterTeam == Team.Player ? playerFaction : enemyFaction;
        GameObject prefab = faction == Faction.Human ? spell.effectHuman : spell.effectUndead;

        if (prefab == null) prefab = spell.effectUndead;
        if (prefab == null) return;

        GameObject fx = Instantiate(prefab, new Vector3(point.x, 0.5f, point.z), Quaternion.identity);

        SpellEffect effect = fx.GetComponent<SpellEffect>();
        if (effect != null)
            effect.Play(spell.radius);
    }
}
