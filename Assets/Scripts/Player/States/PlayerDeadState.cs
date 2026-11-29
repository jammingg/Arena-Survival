using UnityEngine;

public class PlayerDeadState : PlayerBaseState
{
    public PlayerDeadState(PlayerController controller) : base(controller)
    {
    }
    public override void Enter()
    {
        controller.Motor.Stop();
        controller.Camera.UnlockCursor();
    }
}
