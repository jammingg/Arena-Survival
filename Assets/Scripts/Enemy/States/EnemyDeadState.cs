using UnityEngine;

public class EnemyDeadState : EnemyBaseState
{
    public EnemyDeadState(EnemyController controller) : base(controller)
    {
    }
    public override void Enter()
    {
        controller.Motor.Stop();
        Object.Destroy(controller.gameObject);
    }

}
