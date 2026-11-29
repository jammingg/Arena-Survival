using UnityEngine;

public class EnemyChaseState : EnemyBaseState
{
    public EnemyChaseState(EnemyController controller) : base(controller)
    {
        
    }
    public override void Enter()
    {
        controller.Motor.Resume();

    }
    public override void Tick()
    {
        
        if (controller.Target == null)
        {
            // no target, back to Idle state
            controller.StateMachine.ChangeState(controller.IdleState);
        
            return;
        }

        // calculate the distance between enemy and player
        float distance = Vector3.Distance(controller.Target.position, controller.transform.position);

        // if the distance between player and enemy is less than attack range, change to attack state.
        if (distance <= controller.Data.AttackRange)
        {
            controller.StateMachine.ChangeState(controller.AttackState);

            return;
        }

        // if the distance is larger than detectionrange, back to IdleState
        if (distance > controller.Data.DetectionRange)
        {
            controller.StateMachine.ChangeState(controller.IdleState);

            return;
        }

        // chase the target
        controller.Motor.MoveTo(controller.Target.position);
    }



    public override void Exit()
    {
        controller.Motor.Stop();
    }


}
