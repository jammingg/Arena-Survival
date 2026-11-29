using UnityEngine;
using UnityEngine.AI;

[RequireComponent (typeof(NavMeshAgent))]
public class EnemyMotor : MonoBehaviour
{
    private NavMeshAgent _agent;

    // properties
    public bool IsMoving => _agent.velocity.sqrMagnitude > 0.01f;
    public float RemainingDistance => _agent.remainingDistance;
    public bool IsOnNavMesh => _agent.isOnNavMesh;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

    }

    public void Initialize(EnemyData data)
    {

        _agent.speed = data.MoveSpeed;
        _agent.stoppingDistance = data.AttackRange * 0.8f;

    }

    public void MoveTo(Vector3 target)
    {
        if (!IsOnNavMesh) return;
        _agent.isStopped = false;
        _agent.SetDestination(target);
    }

    public void Stop()
    {
        if (!IsOnNavMesh) return;
        _agent.isStopped = true;
    }

    public void Resume()
    {
        if (!IsOnNavMesh) return;
        _agent.isStopped = false;
    }
}
