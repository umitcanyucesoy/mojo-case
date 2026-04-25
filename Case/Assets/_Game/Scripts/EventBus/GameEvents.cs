using _Game.Scripts.Core.Unit;

namespace _Game.Scripts.Events
{
    public struct UnitClickedEvent : IEvent
    {
        public Unit unit;
    }
}
