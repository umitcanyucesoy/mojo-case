using _Game.Scripts.Core.Enums;
using _Game.Scripts.Core.Slot;

namespace _Game.Scripts.Core.GameFlow
{
    public interface IGameFlowController
    {
        public GameState CurrentState { get; }

        public void Initialize(ISlotController slotController);
    }
}
