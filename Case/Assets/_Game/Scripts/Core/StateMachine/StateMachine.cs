namespace _Game.Scripts.Core.StateMachine
{
    public class StateMachine<TContext>
    {
        private readonly TContext _context;
        private IState<TContext> _current;

        public IState<TContext> Current => _current;

        public StateMachine(TContext context)
        {
            _context = context;
        }

        public void ChangeState(IState<TContext> next)
        {
            if (_current == next) return;

            _current?.Exit(_context);
            _current = next;
            _current?.Enter(_context);
        }
    }
}
