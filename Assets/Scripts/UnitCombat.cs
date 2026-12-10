using UnityEngine;

[RequireComponent(typeof(Unit), typeof(UnitMovement))]

public class UnitCombat : MonoBehaviour
{
    private Unit unit;
    private UnitMovement movement;
    private Targetable target;
    private float attackTimer;
    private bool locked;
    private bool useEvents;

    private UnitAnimation anim;

    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private AudioClip attackSound;

    private void Awake()
    {
        unit = GetComponent<Unit>();
        movement = GetComponent<UnitMovement>();
        anim = GetComponent<UnitAnimation>();
        useEvents = GetComponentInChildren<AttackEvents>() != null;
    }

    private bool CanAttack(Targetable t)
    {
        UnitData d = unit.Data;

        if (t.IsBuilding) return d.attacksGround || d.attacksOnlyBuildings;
        if (d.attacksOnlyBuildings) return false;
        if (t.IsFlying) return d.attacksAir;
        return d.attacksGround;
    }

    private Targetable FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, unit.Data.detectionRange);

        Targetable best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Targetable candidate = hit.GetComponentInParent<Targetable>();

            if (candidate == null) continue;
            if (candidate.Team == unit.Team) continue;
            if (candidate.Health.IsDead) continue;
            if (!CanAttack(candidate)) continue;

            float distance = Vector3.Distance(transform.position, candidate.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = candidate;
            }
        }

        return best;
    }

    private void Attack()
    {
        // Works for both animation-event attacks and timer-based attacks.
        AudioManager.Play(attackSound, 0.4f);
        if (projectilePrefab == null)
        {
            target.Health.TakeDamage(unit.Data.damage);
            return;
        }

        Vector3 start = muzzle != null ? muzzle.position : transform.position + Vector3.up;
        Projectile p = Instantiate(projectilePrefab, start, Quaternion.identity);
        p.Launch(target, unit.Data.damage);
    }

    private void FaceTarget(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, 360f * Time.deltaTime);
    }

    private bool IsTargetValid()
    {
        if (target == null) return false;
        if (target.Health.IsDead) return false;

        float distance = Vector3.Distance(transform.position, target.transform.position);
        return distance <= unit.Data.detectionRange * 1.5f;
    }

    private void Update()
    {
        if (unit.Data == null) return;

        if (!IsTargetValid())
        {
            target = null;
            locked = false;
        }

        if (!locked)
            target = FindTarget();

        if (target == null)
        {
            SetAttackAnim(false);
            movement.Resume();
            return;
        }

        movement.Stop();

        Vector3 closest = target.ClosestPoint(transform.position);
        closest.y = transform.position.y;

        float distance = Vector3.Distance(transform.position, closest);

        if (distance > unit.Data.attackRange)
        {
            SetAttackAnim(false);
            movement.MoveTo(closest);
            return;
        }

        locked = true;
        SetAttackAnim(true);
        movement.Halt();
        FaceTarget(target.transform.position);

        if (useEvents) return;
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Attack();
            attackTimer = unit.Data.attackInterval;
        }
    }

    private void SetAttackAnim(bool value)
    {
        if (anim != null) anim.SetAttacking(value);
    }

    public void AttackFromEvent()
    {
        if (target == null || target.Health.IsDead) return;
        Attack();
    }
}
