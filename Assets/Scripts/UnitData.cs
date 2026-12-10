using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewUnit", menuName = "Arcane Towers/Unit Data")]

public class UnitData : CardData
{
    [FormerlySerializedAs("prefab")] public GameObject undeadPrefab;
    public GameObject humanPrefab;

    public GameObject GetPrefab(Faction faction)
    {
        GameObject p = faction == Faction.Human ? humanPrefab : undeadPrefab;
        return p != null ? p : undeadPrefab;
    }

    public float maxHealth = 300f;
    public float damage = 40f;
    public float attackInterval = 1f;
    public float moveSpeed = 2f;

    public float detectionRange = 4f;
    public float attackRange = 1.5f;

    public bool isFlying = false;
    public bool attacksGround = true;
    public bool attacksAir = false;
    public bool attacksOnlyBuildings = false;
}
