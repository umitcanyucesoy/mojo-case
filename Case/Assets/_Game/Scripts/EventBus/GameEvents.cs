using _Game.Scripts.Core.Slot;
using _Game.Scripts.Core.Unit;

namespace _Game.Scripts.Events
{
    public struct UnitClickedEvent : IEvent
    {
        public Unit unit;
    }
    
    public struct UnitShiftedEvent : IEvent
    {
        public Unit unit;
        public Slot slot;
    }
    
    public struct UnitSlottedEvent : IEvent { public Unit unit; }
    
    public struct UnitsMatchedEvent : IEvent
    {
        public Unit unit1;
        public Unit unit2;
        public Unit unit3;
    }
}
