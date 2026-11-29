using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    public EnemyAttackState(EnemyController controller) : base(controller)
    {
    }

    public override void Enter()
    {
        controller.Motor.Stop();
    }

    public override void Tick()
    {
        if(controller.Target == null)
        {
            controller.StateMachine.ChangeState(controller.IdleState);
            return;
        }

        float distance = Vector3.Distance(controller.Target.position, controller.transform.position);
        if (distance > controller.Data.AttackRange)
        {
            controller.StateMachine.ChangeState(controller.ChaseState);
            return;
        }
        if (!controller.Target.TryGetComponent<IDamageable>(out var damageable)) return;
        controller.Combat.Attack(damageable);
    }
}
