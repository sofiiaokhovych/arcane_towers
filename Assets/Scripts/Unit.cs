using UnityEngine;

[RequireComponent(typeof(Health), typeof(Targetable))]
public class Unit : MonoBehaviour
{
    [SerializeField] private UnitData data;
    [SerializeField] private Team team;

    private Health health;
    private Targetable targetable;

    public UnitData Data => data;
    public Team Team => team;
    public Health Health => health;

    private void Awake()
    {
        health = GetComponent<Health>();
        targetable = GetComponent<Targetable>();
        ApplyData();
    }

    private void ApplyData()
    {
        if (data == null) return;
        health.SetMaxHealth(data.maxHealth);
        targetable.Setup(team, data.isFlying, false);
    }

    public void Initialize(UnitData newData, Team newTeam)
    {
        data = newData;
        team = newTeam;
        ApplyData();
    }
}
