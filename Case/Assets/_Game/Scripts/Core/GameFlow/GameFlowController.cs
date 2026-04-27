using _Game.Scripts.Core.Enums;
using _Game.Scripts.Events;
using UnityEngine;
using LevelData = _Game.Scripts.Core.Data.LevelData;

namespace _Game.Scripts.Core.GameFlow
{
    public class GameFlowController : MonoBehaviour, IGameFlowController
    {
        private int _remainingUnits;

        public GameState CurrentState { get; private set; } = GameState.Playing;

        private void OnEnable()
        {
            EventBus.Subscribe<LevelStartedEvent>(OnLevelStarted);
            EventBus.Subscribe<UnitsMatchedEvent>(OnUnitsMatched);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
            EventBus.Unsubscribe<UnitsMatchedEvent>(OnUnitsMatched);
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
