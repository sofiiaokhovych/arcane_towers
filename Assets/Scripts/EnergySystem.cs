using UnityEngine;

public class EnergySystem : MonoBehaviour
{
    [SerializeField] private float maxEnergy = 10f;
    [SerializeField] private float startEnergy = 5f;
    [SerializeField] private float regenPerSecond = 0.5f;
    [SerializeField] private float currentEnergy;

    private float multiplier = 1f;

    public float CurrentEnergy => currentEnergy;
    public float MaxEnergy => maxEnergy;

    private void Awake()
    {
        currentEnergy = startEnergy;
    }

    private void Update()
    {
        if (currentEnergy >= maxEnergy) return;

        currentEnergy += regenPerSecond * multiplier * Time.deltaTime;
        currentEnergy = Mathf.Min(currentEnergy, maxEnergy);
    }

    public bool CanSpend(int amount)
    {
        return currentEnergy >= amount;
    }

    public bool TrySpend(int amount)
    {
        if (!CanSpend(amount)) return false;

        currentEnergy -= amount;
        return true;
    }

    [ContextMenu("Test Spend 3")]
    private void TestSpend()
    {
        Debug.Log(TrySpend(3) ? "Списано 3" : "Не вистачає енергії");
    }

    public void SetRegenMultiplier(float value)
    {
        multiplier = value;
    }
}
