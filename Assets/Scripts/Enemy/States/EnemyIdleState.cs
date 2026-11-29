using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    public EnemyIdleState(EnemyController controller) : base(controller)
    {
    }
    public override void Enter()
    {
        controller.Motor.Stop();
    }

    public override void Tick()
    {
        if (controller.Target == null) return;
        // if the distance between enemy and player is less than the dection ranage, change to chase state.
        if (Vector3.Distance(controller.Target.position, controller.transform.position) <= controller.Data.DetectionRange)
        {
            controller.StateMachine.ChangeState(controller.ChaseState);
            return;
        }
    }
}
