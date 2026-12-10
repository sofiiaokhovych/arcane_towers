using UnityEngine;
using UnityEngine.AI;


public class PlayerController : MonoBehaviour
{
    [SerializeField] private CardSystem cards;
    [SerializeField] private EnergySystem energy;
    [SerializeField] private UnitSpawner spawner;
    [SerializeField] private SpellCaster caster;

    [SerializeField] private Transform testPoint;

    [SerializeField] private GameManager gameManager;

    private bool IsValidUnitPoint(UnitData unit, Vector3 point)
    {
        if (point.z > -1.5f) return false;
        if (unit.isFlying) return true;

        return NavMesh.SamplePosition(point, out NavMeshHit hit, 0.5f, NavMesh.AllAreas);
    }

    public bool CanPlace(CardData card, Vector3 point)
    {
        if (card is UnitData unit) return IsValidUnitPoint(unit, point);
        return true;
    }

    public bool TryPlayCard(int handIndex, Vector3 point)
    {
        if (gameManager.State != MatchState.Playing)
        {
            Debug.Log("Матч закінчено");
            return false;
        }

        CardData card = cards.GetHandCard(handIndex);

        if (!energy.CanSpend(card.cost))
        {
            Debug.Log("Не вистачає енергії");
            return false;
        }

        if (card is UnitData unit)
        {
            if (!IsValidUnitPoint(unit, point))
            {
                Debug.Log("Сюди не можна поставити юніта");
                return false;
            }

            spawner.Spawn(unit, point);
        }
        else if (card is SpellData spell)
        {
            caster.Cast(spell, point, Team.Player);
        }

        energy.TrySpend(card.cost);
        cards.CycleCard(handIndex);
        return true;
    }

    [ContextMenu("Test Play Slot 0")]
    private void TestPlay()
    {
        TryPlayCard(0, testPoint.position);
    }
}
