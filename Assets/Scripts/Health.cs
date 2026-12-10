using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 1000f;
    private float currentHealth;
    public bool IsDead => currentHealth <= 0;
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public event System.Action<Health> Died;

    public event System.Action<float> Damaged;

    public bool DestroyOnDeath { get; set; } = true;

    private void Awake()
    {
        currentHealth = maxHealth;
        gameObject.AddComponent<HitFlash>();
    }

    public void SetMaxHealth(float value)
    {
        maxHealth = value;
        currentHealth = value;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        currentHealth -= amount;
        Damaged?.Invoke(amount);
        Debug.Log($"{name}: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log($"{name}: {currentHealth}/{maxHealth}");
    }

    private void Die()
    {
        Died?.Invoke(this);
        if (DestroyOnDeath)
            Destroy(gameObject);
    }

    [ContextMenu("Test Damage 1000")]
    private void TestDamage()
    {
        TakeDamage(1000f);
    }
}
