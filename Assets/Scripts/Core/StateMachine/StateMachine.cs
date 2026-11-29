
using System;

// State machine class. control states
public class StateMachine  
{
    private IState currentState;
    public IState CurrentState => currentState;

    // change state: exit current state and enter new state
    public void ChangeState(IState newState)
    {
        if (newState == null) throw new ArgumentNullException("Changing state to null.");
        if (currentState == newState) return;
        if (currentState != null) currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void Tick()
    {
        currentState?.Tick();
    }

    public void FixedTick()
    {
        currentState?.FixedTick();
    }

}
