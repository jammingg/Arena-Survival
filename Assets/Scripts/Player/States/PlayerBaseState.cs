

// Player state abstract
public abstract class PlayerBaseState : IState
{
    // prevent state to change controller
    protected readonly PlayerController controller;
    protected PlayerBaseState(PlayerController controller)
    {
        this.controller = controller;
    }

    // player state can optionally be overridden
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void FixedTick() { }
    public virtual void Tick() { }
}
