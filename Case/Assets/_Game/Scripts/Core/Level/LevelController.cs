using System.Collections.Generic;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Core.Unit;
using _Game.Scripts.Events;
using _Game.Scripts.Service;
using UnityEngine;
using LevelData = _Game.Scripts.Core.Data.LevelData;

namespace _Game.Scripts.Core.Level
{
    public class LevelController : MonoBehaviour, ILevelController
    {
        [SerializeField] private List<LevelData> levels = new();
        [SerializeField] private int             currentLevelIndex;

        private IUnitController _unitController;

        public int CurrentLevelIndex => currentLevelIndex;

        public void Initialize(IUnitController unitController)
        {
            _unitController = unitController;
        }

        public void StartLevel() => StartLevel(currentLevelIndex);

        public void StartLevel(int index)
        {
            currentLevelIndex = index;

            var level = levels[index];
            var grid  = ServiceLocator.Get<IGridService>();

            grid.BuildGrid(level);
            _unitController.SpawnUnits(level);

            EventBus.Publish(new LevelStartedEvent { levelData = level });
        }
    }
}
