using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text text;

    private Health health;
    private Camera cam;

    private void Start()
    {
        health = GetComponentInParent<Health>();
        cam = Camera.main;
        slider.maxValue = health.MaxHealth;
    }

    private void Update()
    {
        slider.value = health.CurrentHealth;
        text.text = Mathf.CeilToInt(health.CurrentHealth).ToString();
    }

    private void LateUpdate()
    {
        transform.rotation = cam.transform.rotation;
    }
}
