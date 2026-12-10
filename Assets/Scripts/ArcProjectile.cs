using UnityEngine;

public class ArcProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private float arcHeight = 3f;

    private Targetable target;
    private float damage;
    private Vector3 startPosition;
    private Vector3 aimPoint;
    private float duration;
    private float t;

    public void Launch(Targetable newTarget, float newDamage)
    {
        target = newTarget;
        damage = newDamage;
        startPosition = transform.position;
        aimPoint = target.transform.position + Vector3.up * 0.8f;

        float distance = Vector3.Distance(startPosition, aimPoint);
        duration = Mathf.Max(0.2f, distance / speed);
    }
    private void Update()
    {
        if (target != null && !target.Health.IsDead)
            aimPoint = target.transform.position + Vector3.up * 0.8f;

        t += Time.deltaTime / duration;
        float p = Mathf.Min(t, 1f);

        Vector3 previous = transform.position;
        Vector3 flat = Vector3.Lerp(startPosition, aimPoint, p);
        float arc = arcHeight * 4f * p * (1f - p);

        transform.position = flat + Vector3.up * arc;

        Vector3 move = transform.position - previous;
        if (move.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(move);

        if (t >= 1f)
        {
            if (target != null && !target.Health.IsDead)
                target.Health.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}
