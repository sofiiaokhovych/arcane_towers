using UnityEngine;

public class UnitAnimation : MonoBehaviour
{
    private Animator animator;
    private Vector3 lastPosition;

    [SerializeField] private float walkAnimSpeed = 1f;
    [SerializeField] private float attackAnimSpeed = 1f;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.SetFloat("WalkMult", walkAnimSpeed);
            animator.SetFloat("AttackMult", attackAnimSpeed);
        }
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (animator == null) return;
        if (Time.deltaTime <= 0f) return;

        float speed = (transform.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = transform.position;

        animator.SetFloat("Speed", speed, 0.1f, Time.deltaTime);
    }

    public bool IsAttacking { get; private set; }

    public void SetAttacking(bool value)
    {
        IsAttacking = value;

        if (animator != null)
            animator.SetBool("Attacking", value);
    }

    private void Start()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;

        Unit unit = GetComponent<Unit>();
        if (unit.Data == null) return;

        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (!clip.name.ToLower().Contains("attack")) continue;

            animator.SetFloat("AttackMult", clip.length / unit.Data.attackInterval);
            break;
        }
    }
}
