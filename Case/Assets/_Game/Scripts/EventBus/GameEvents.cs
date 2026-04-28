using _Game.Scripts.Core.Slot;
using _Game.Scripts.Core.Unit;
using LevelData = _Game.Scripts.Core.Data.LevelData;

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

    public struct LevelStartedEvent : IEvent
    {
        public LevelData levelData;
        public int       levelIndex;
    }

    public struct BoardEvaluatedEvent : IEvent { }

    public struct GameWonEvent : IEvent { }

    public struct GameLostEvent : IEvent { }

    public struct NextLevelRequestedEvent : IEvent { }

    public struct RestartLevelRequestedEvent : IEvent { }
}
