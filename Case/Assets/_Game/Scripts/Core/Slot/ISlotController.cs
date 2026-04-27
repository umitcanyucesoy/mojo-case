using System.Collections.Generic;

namespace _Game.Scripts.Core.Slot
{
    public interface ISlotController
    {
        bool IsFull { get; }
        
        IReadOnlyList<Slot> Slots { get; }
        int FilledCount { get; }
        void RemoveMatchedAndShift(int startIndex);
        
        bool TryReserveSlot(Unit.Unit unit, out Slot slot);
        void Clear();
    }
}
