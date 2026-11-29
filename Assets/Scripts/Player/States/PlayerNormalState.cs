using UnityEngine;

public class PlayerNormalState : PlayerBaseState
{
    // stores the latest movement input
    private Vector2 moveInput;
    private bool jumpRequested;
    public PlayerNormalState(PlayerController controller) : base(controller)
    {

    }

    public override void Enter()
    {
        moveInput = Vector2.zero;
        jumpRequested = false;
        controller.Camera.LockCursor();
    }

    public override void Tick()
    {
        if (this.controller.InputReader.DashPressed && controller.Dash.CanDash == true)
        {
            //Debug.Log("Dash button pressed");
            //Debug.Log($"CanDash: {controller.Dash.CanDash}");
            controller.StateMachine.ChangeState(controller.DashState);
            return;

        }
        if (this.controller.InputReader.AttackPressed && controller.Combat.CanAttack == true)
        {
            controller.Combat.Attack();


        }

        moveInput = this.controller.InputReader.MoveInput;
        if(this.controller.InputReader.JumpPressed)
        {
            jumpRequested = true;
        }
        


        controller.Camera.Look(controller.InputReader.LookInput);
    }

    public override void FixedTick()
    {
        this.controller.Motor.Move(moveInput);
        if (jumpRequested)
        {
            this.controller.Motor.Jump();
            jumpRequested = false;
        }
        controller.Camera.ApplyRotation();
    }
    public override void Exit()
    {
        moveInput = default;
        jumpRequested = default;
    }

}