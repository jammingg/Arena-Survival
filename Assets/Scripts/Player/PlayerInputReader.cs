using UnityEngine;

// read input and expose it to other player components
public class PlayerInputReader : MonoBehaviour
{
    private PlayerInputActions inputActions;


    public Vector2 MoveInput => inputActions.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => inputActions.Player.Look.ReadValue<Vector2>();
    public bool JumpPressed => inputActions.Player.Jump.WasPressedThisFrame();
    public bool DashPressed => inputActions.Player.Dash.WasPressedThisFrame();
    public bool AttackPressed => inputActions.Player.Attack.WasPressedThisFrame();



    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }
    private void OnDisable()
    {
        inputActions.Player.Disable();
    }
    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

}
