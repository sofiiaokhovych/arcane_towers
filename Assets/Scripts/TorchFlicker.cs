using UnityEngine;

public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private float baseIntensity = 1.2f;
    [SerializeField] private float amount = 0.35f;
    [SerializeField] private float speed = 6f;

    private Light torchLight;
    private float seed;

    private void Awake()
    {
        torchLight = GetComponent<Light>();
        seed = Random.value * 100f;
    }

    private void Update()
    {
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        torchLight.intensity = baseIntensity + (n - 0.5f) * 2f * amount;
    }
}