using _Game.Scripts.Core.Enums;
using _Game.Scripts.Core.Slot;
using _Game.Scripts.Events;
using UnityEngine;
using LevelData = _Game.Scripts.Core.Data.LevelData;

namespace _Game.Scripts.Core.GameFlow
{
    public class GameFlowController : MonoBehaviour, IGameFlowController
    {
        private ISlotController _slotController;
        private int _remainingUnits;

        public GameState CurrentState { get; private set; } = GameState.Playing;

        public void Initialize(ISlotController slotController)
        {
            _slotController = slotController;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<LevelStartedEvent>(OnLevelStarted);
            EventBus.Subscribe<UnitsMatchedEvent>(OnUnitsMatched);
            EventBus.Subscribe<BoardEvaluatedEvent>(OnBoardEvaluated);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
            EventBus.Unsubscribe<UnitsMatchedEvent>(OnUnitsMatched);
            EventBus.Unsubscribe<BoardEvaluatedEvent>(OnBoardEvaluated);
        }

        private void OnLevelStarted(LevelStartedEvent e)
        {
            CurrentState = GameState.Playing;
            _remainingUnits = CountUnits(e.levelData);
        }

        private void OnUnitsMatched(UnitsMatchedEvent e)
        {
            if (CurrentState != GameState.Playing) return;

            _remainingUnits -= 3;

            if (_remainingUnits <= 0)
            {
                CurrentState = GameState.Won;
                EventBus.Publish(new GameWonEvent());
            }
        }

        private void OnBoardEvaluated(BoardEvaluatedEvent e)
        {
            if (CurrentState != GameState.Playing) return;
            if (_slotController == null) return;

            if (_slotController.IsFull)
            {
                bool allUnitsSettled = true;
                for (int i = 0; i < _slotController.FilledCount; i++)
                {
                    var unit = _slotController.Slots[i].CurrentUnit;
                    if (unit && !unit.IsSlotted)
                    {
                        allUnitsSettled = false;
                        break;
                    }
                }

                if (allUnitsSettled)
                {
                    CurrentState = GameState.Lost;
                    EventBus.Publish(new GameLostEvent());
                }
            }
        }

        private static int CountUnits(LevelData levelData)
        {
            var count = 0;
            for (var x = 0; x < levelData.Width; x++)
                for (var y = 0; y < levelData.Height; y++)
                    if (levelData.GetColor(x, y) != UnitColor.None)
                        count++;
            return count;
        }
    }
}
