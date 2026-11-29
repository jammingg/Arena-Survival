using UnityEngine;

// Controller calls different state, and the state controls the actual preforments.
[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerMotor))]
[RequireComponent(typeof(PlayerCamera))]
[RequireComponent (typeof(PlayerDash))]
[RequireComponent (typeof(PlayerCombat))]
[RequireComponent (typeof(Health))]
public class PlayerController : MonoBehaviour
{
    private StateMachine _stateMachine;
    private PlayerInputReader _inputReader;
    private PlayerNormalState _normalState;
    private PlayerDashState _dashState;
    private PlayerDeadState _deadstate;

    private PlayerMotor _motor;
    private PlayerCamera _camera;
    private PlayerDash _dash;
    private PlayerCombat _combat;
    private Health _playerHealth;


    // properties
    public StateMachine StateMachine => _stateMachine;
    public PlayerInputReader InputReader => _inputReader;
    public PlayerNormalState NormalState => _normalState;
    public PlayerDashState DashState => _dashState;
    public PlayerDeadState DeadState => _deadstate;

    public PlayerMotor Motor => _motor;
    public PlayerCamera Camera => _camera;
    public PlayerDash Dash => _dash;
    public PlayerCombat Combat => _combat;
    public Health PlayerHealth => _playerHealth;

    private void Awake()
    {
        // Retrieve components
        _inputReader = GetComponent<PlayerInputReader>();
        _motor = GetComponent<PlayerMotor>();
        _camera = GetComponent<PlayerCamera>();
        _dash = GetComponent<PlayerDash>();
        _combat = GetComponent<PlayerCombat>();
        _playerHealth = GetComponent<Health>();

        // Initialize states machine
        _stateMachine = new StateMachine();

        // Initialize state 
        _normalState = new PlayerNormalState(this);
        _dashState = new PlayerDashState(this);
        _deadstate = new PlayerDeadState(this);

    }
    private void OnDied()
    {
        _stateMachine.ChangeState(DeadState);
    }
    private void OnEnable()
    {
        _playerHealth.Died += OnDied;
    }

    private void OnDisable()
    {
        _playerHealth.Died -= OnDied;
    }

    private void Start()
    {
        _stateMachine.ChangeState(_normalState);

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
