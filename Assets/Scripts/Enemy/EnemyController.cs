using System;
using UnityEngine;

[RequireComponent (typeof(EnemyMotor))]
[RequireComponent (typeof(Health))]
[RequireComponent (typeof(EnemyCombat))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    private EnemyData _data;
    private StateMachine _stateMachine;
    private EnemyMotor _motor;
    private Health _health;
    private Transform _target;
    private EnemyChaseState _chaseState;
    private EnemyIdleState _idleState;
    private EnemyAttackState _attackState;
    private EnemyDeadState _deadState;

    private EnemyCombat _combat;


    public EnemyData Data => _data;
    public StateMachine StateMachine => _stateMachine;
    public EnemyMotor Motor => _motor;
    public Health Health => _health;
    public Transform Target => _target;

    public EnemyChaseState ChaseState => _chaseState;
    public EnemyAttackState AttackState => _attackState;
    public EnemyDeadState DeadState => _deadState;
    public EnemyIdleState IdleState => _idleState;

    public EnemyCombat Combat => _combat;

    private void Awake()
    {
        _motor = GetComponent<EnemyMotor>();
        _health = GetComponent<Health>();
        _combat = GetComponent<EnemyCombat>();

        _stateMachine = new StateMachine();

        _idleState = new EnemyIdleState(this);
        _chaseState = new EnemyChaseState(this);
        _attackState = new EnemyAttackState(this);
        _deadState = new EnemyDeadState(this);

        
    }

    private void OnEnable()
    {
        _health.Died += OnDied;
    }

    private void OnDied()
    {
        _stateMachine.ChangeState(DeadState);
    }

    private void OnDisable()
    {
        _health.Died -= OnDied;
    }

    public void Initialize(EnemyData data, Transform target)
    {
        _data = data;
        _target = target;
        
        _motor.Initialize(data);
        _health.Initialize(data.MaxHealth);
        _combat.Initialize(data);

        _renderer.sharedMaterial = data.EnemyMaterial;
        _stateMachine.ChangeState(IdleState);
        
    }

    private void Update()
    {
        _stateMachine.Tick();
    }

    private void FixedUpdate()
    {
        _stateMachine.FixedTick();
    }

}
