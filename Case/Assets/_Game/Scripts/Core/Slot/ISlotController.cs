namespace _Game.Scripts.Core.Slot
{
    public interface ISlotController
    {
        bool IsFull { get; }
        bool TryReserveSlot(Unit.Unit unit, out Slot slot);
        void Clear();
    }
}
