using UnityEngine;

[RequireComponent(typeof(Health), typeof(Targetable))]

public class Tower : MonoBehaviour
{
    [SerializeField] private Team team;
    [SerializeField] private bool isMainFortress;

    [SerializeField] private float damage = 50f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private float attackInterval = 1f;

    [SerializeField] private ArcProjectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private AudioClip shotSound;
    [SerializeField, Range(0f, 1f)] private float shotVolume = 0.3f;

    public event System.Action Shot;


    private Health health;
    public Team Team => team;
    public bool IsMainFortress => isMainFortress;
    public Health Health => health;
    private float attackTimer;

    private void Awake()
    {
        health = GetComponent<Health>();
        GetComponent<Targetable>().Setup(team, false, true);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    private Targetable FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange);

        Targetable best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Targetable candidate = hit.GetComponentInParent<Targetable>();

            if (candidate == null) continue;
            if (candidate.Team == team) continue;
            if (candidate.IsBuilding) continue;
            if (candidate.Health.IsDead) continue;

            float distance = Vector3.Distance(transform.position, candidate.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = candidate;
            }
        }

        return best;
    }

    private void Update()
    {
        if (health.IsDead) return;
        Targetable target = FindTarget();
        if (target == null) return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Fire(target);
            attackTimer = attackInterval;
        }
    }

    private void Fire(Targetable target)
    {
        Shot?.Invoke();
        AudioManager.Play(shotSound, shotVolume);

        if (projectilePrefab == null)
        {
            target.Health.TakeDamage(damage);
            return;
        }

        Vector3 start = muzzle != null ? muzzle.position : transform.position + Vector3.up * 2f;
        ArcProjectile p = Instantiate(projectilePrefab, start, Quaternion.identity);
        p.Launch(target, damage);
    }
}
