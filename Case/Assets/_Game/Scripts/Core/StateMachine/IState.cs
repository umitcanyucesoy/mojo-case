namespace _Game.Scripts.Core.StateMachine
{
    public interface IState<in TContext>
    {
        void Enter(TContext context);
        void Exit(TContext context);
    }
}
