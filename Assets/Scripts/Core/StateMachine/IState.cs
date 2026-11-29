

// interface for state
public interface IState 
{
    // Entering a state
    void Enter();

    // Leaving a state
    void Exit();

    // Called every frame through Update
    void Tick();

    // Called through FixedUpdate for physics
    void FixedTick();
}
