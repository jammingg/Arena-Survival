using UnityEngine;

public abstract class EnemyBaseState : IState
{
    protected readonly EnemyController controller;
    protected EnemyBaseState(EnemyController controller)
    {
        this.controller = controller;
    }
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void FixedTick() { }
    public virtual void Tick() { }
}
