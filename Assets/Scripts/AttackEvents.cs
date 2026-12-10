using UnityEngine;

public class AttackEvents : MonoBehaviour
{
    private UnitCombat combat;

    private void Awake()
    {
        combat = GetComponentInParent<UnitCombat>();
    }

    public void OnAttackHit()
    {
        combat.AttackFromEvent();
    }
}