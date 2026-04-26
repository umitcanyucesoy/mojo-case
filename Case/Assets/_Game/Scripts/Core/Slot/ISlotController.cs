namespace _Game.Scripts.Core.Slot
{
    public interface ISlotController
    {
        bool IsFull { get; }
        bool TryPlaceUnit(Unit.Unit unit);
        void Clear();
    }
}
