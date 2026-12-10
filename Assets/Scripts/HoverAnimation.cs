using UnityEngine;

public class HoverAnimation : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float height = 0.7f;
    [SerializeField] private float bobAmount = 0.15f;
    [SerializeField] private float bobSpeed = 3.5f;
    [SerializeField] private float lungeAmount = 0.4f;
    [SerializeField] private float lungeSpeed = 6f;

    [SerializeField] private float spinSpeed = 0f;
    [SerializeField] private float attackSpinBoost = 0f;
    [SerializeField] private float swayAngle = 0f;
    [SerializeField] private float swaySpeed = 1.5f;
    [SerializeField] private float pulseAmount = 0f;
    [SerializeField] private float pulseSpeed = 3f;

    [SerializeField] private float attackTilt = 25f;
    [SerializeField] private float tiltSpeed = 8f;

    private UnitAnimation unitAnimation;
    private float phase;
    private float spin;
    private float tilt;
    private Quaternion baseRotation;
    private Vector3 baseScale;

    private void Awake()
    {
        unitAnimation = GetComponent<UnitAnimation>();
        phase = Random.value * 10f;

        baseRotation = visual.localRotation;
        baseScale = visual.localScale;
    }

    private void Update()
    {
        bool attacking = unitAnimation != null && unitAnimation.IsAttacking;

        float bob = Mathf.Sin((Time.time + phase) * bobSpeed) * bobAmount;

        float lunge = 0f;
        if (attacking)
            lunge = Mathf.Max(0f, Mathf.Sin(Time.time * lungeSpeed)) * lungeAmount;

        visual.localPosition = new Vector3(0f, height + bob, lunge);

        spin += (spinSpeed + (attacking ? attackSpinBoost : 0f)) * Time.deltaTime;
        float sway = Mathf.Sin((Time.time + phase) * swaySpeed) * swayAngle;
        tilt = Mathf.Lerp(tilt, attacking ? attackTilt : 0f, tiltSpeed * Time.deltaTime);

        visual.localRotation = baseRotation * Quaternion.Euler(sway + tilt, spin, sway * 0.5f);

        float pulse = 1f + Mathf.Sin((Time.time + phase) * pulseSpeed) * pulseAmount;
        visual.localScale = baseScale * pulse;
    }
}