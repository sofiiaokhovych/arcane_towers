using UnityEngine;

[RequireComponent(typeof(Health))]

public class Targetable : MonoBehaviour
{
    [SerializeField] private Team team;
    [SerializeField] private bool isFlying;
    [SerializeField] private bool isBuilding;

    private Health health;
    private Collider col;

    public Team Team => team;
    public bool IsFlying => isFlying;
    public bool IsBuilding => isBuilding;
    public Health Health => health;

    private void Awake()
    {
        health = GetComponent<Health>();
        col = GetComponentInChildren<Collider>();
    }

    public void Setup(Team newTeam, bool newIsFlying, bool newIsBuilding)
    {
        team = newTeam;
        isFlying = newIsFlying;
        isBuilding = newIsBuilding;
    }

    public Vector3 ClosestPoint(Vector3 from)
    {
        return col.ClosestPoint(from);
    }
}
