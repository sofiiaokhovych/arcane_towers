using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Unit))]

public class UnitMovement : MonoBehaviour
{
    private Unit unit;
    private Transform[] path;
    private int currentIndex;

    private NavMeshAgent agent;

    public bool IsStopped { get; private set; }

    [SerializeField] private float arriveDistance = 1.2f;

    private void Awake()
    {
        unit = GetComponent<Unit>();
        agent = GetComponent<NavMeshAgent>();
    }

    public void SetPath(Transform[] newPath)
    {
        path = newPath;
        if (agent != null) agent.speed = unit.Data.moveSpeed;
        PickNextWaypoint();
    }

    public void MoveTo(Vector3 point)
    {
        if (agent != null)
        {
            agent.isStopped = false;
            agent.SetDestination(point);
            return;
        }

        point.y = transform.position.y;
        float step = unit.Data.moveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, point, step);
        Vector3 direction = point - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion look = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, 540f * Time.deltaTime);
        }
    }
    public void Halt()
    {
        if (agent != null) agent.isStopped = true;
    }

    public void Stop()
    {
        IsStopped = true;
    }

    public void Resume()
    {
        if (!IsStopped) return;

        IsStopped = false;
        PickNextWaypoint();
    }

    private void PickNextWaypoint()
    {
        if (path == null || path.Length == 0) return;

        Vector3 finish = path[path.Length - 1].position;

        Vector3 me = transform.position;
        me.y = finish.y;
        float myDistance = Vector3.Distance(me, finish);

        for (int i = 0; i < path.Length; i++)
        {
            if (Vector3.Distance(path[i].position, finish) < myDistance)
            {
                currentIndex = i;
                return;
            }
        }

        currentIndex = path.Length - 1;
    }

    private void Update()
    {
        if (IsStopped || path == null || currentIndex >= path.Length) return;

        Vector3 target = path[currentIndex].position;
        target.y = transform.position.y;

        MoveTo(target);

        if (Vector3.Distance(transform.position, target) < arriveDistance)
            currentIndex++;
    }
}
