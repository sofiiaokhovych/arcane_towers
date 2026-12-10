using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 14f;

    private Targetable target;
    private float damage;

    public void Launch(Targetable newTarget, float newDamage)
    {
        target = newTarget;
        damage = newDamage;
    }

    private void Update()
    {
        if (target == null || target.Health.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 aim = target.ClosestPoint(transform.position);
        Vector3 direction = aim - transform.position;

        if (direction.magnitude < 0.2f)
        {
            target.Health.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        transform.position += direction.normalized * speed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(direction);
    }
}