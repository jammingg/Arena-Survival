using UnityEngine;

public class PlayerDashState : PlayerBaseState
{
    public PlayerDashState(PlayerController controller) : base(controller)
    {
    }
    public override void Enter()
    {
        Debug.Log("Entering DashState");
        controller.Dash.StartDash(controller.Camera.Forward);
        
    }
    public override void Tick()
    {
        controller.Camera.Look(controller.InputReader.LookInput);
    }
    public override void FixedTick()
    {
        if (controller.Dash.IsDashFinished)
        {
            controller.StateMachine.ChangeState(controller.NormalState);    // ChangeState will automatlly call dashsate.exit() 
            return;
        }
       controller.Dash.UpdateDash();
       controller.Camera.ApplyRotation();
    }

    public override void Exit()
    {
        Debug.Log("Exiting DashState");
        controller.Dash.EndDash();
    }
}
