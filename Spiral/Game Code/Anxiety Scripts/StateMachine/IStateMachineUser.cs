public interface IStateMachineUser
{
    public enum TaskCompletion { Incomplete, Failed, Succeeded }
    TaskCompletion taskCompletion { get; set; }
    StateMachine GetStateMachine();
    IState GetInitialState();
}
