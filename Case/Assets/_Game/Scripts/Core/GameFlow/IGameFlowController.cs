using _Game.Scripts.Core.Enums;

namespace _Game.Scripts.Core.GameFlow
{
    public interface IGameFlowController
    {
        public GameState CurrentState { get; }
    }
}
