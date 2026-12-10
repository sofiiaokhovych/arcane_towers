using UnityEngine;

public enum SpellType
{
    Damage,
    Heal
}

[CreateAssetMenu(fileName = "NewSpell", menuName = "Arcane Towers/Spell Data")]
public class SpellData : CardData
{
    public SpellType type;
    public float radius = 3f;
    public float amount = 150f;

    public GameObject effectUndead;
    public GameObject effectHuman;
}