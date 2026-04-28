using System.Collections.Generic;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Core.Unit;
using _Game.Scripts.Events;
using _Game.Scripts.Service;
using _Game.Scripts.Core.Save; 
using UnityEngine;
using LevelData = _Game.Scripts.Core.Data.LevelData;

namespace _Game.Scripts.Core.Level
{
    public class LevelController : MonoBehaviour, ILevelController
    {
        [SerializeField] private List<LevelData> levels = new();
        [SerializeField] private int             currentLevelIndex;

        private IUnitController _unitController;
        private ISaveService    _saveService; 

        public int CurrentLevelIndex => currentLevelIndex;
        public int LevelCount => levels.Count;

        private void OnEnable()
        {
            EventBus.Subscribe<NextLevelRequestedEvent>(OnNextLevelRequested);
            EventBus.Subscribe<RestartLevelRequestedEvent>(OnRestartLevelRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<NextLevelRequestedEvent>(OnNextLevelRequested);
            EventBus.Unsubscribe<RestartLevelRequestedEvent>(OnRestartLevelRequested);
        }

        public void Initialize(IUnitController unitController)
        {
            _unitController = unitController;
            _saveService = ServiceLocator.Get<ISaveService>(); 

            currentLevelIndex = _saveService.GetInt(SaveData.CurrentLevel, 0);
        }

        public void StartLevel() => StartLevel(currentLevelIndex);

        public void StartLevel(int index)
        {
            currentLevelIndex = index;

            _saveService?.SetInt(SaveData.CurrentLevel, currentLevelIndex);
            _saveService?.Save();

            var level = levels[index];
            var grid  = ServiceLocator.Get<IGridService>();

            grid.BuildGrid(level);
            _unitController.SpawnUnits(level);

            EventBus.Publish(new LevelStartedEvent { levelData = level, levelIndex = index });
        }

        public void NextLevel()
        {
            if (levels.Count == 0) return;

            var nextIndex = (currentLevelIndex + 1) % levels.Count;
            StartLevel(nextIndex);
        }

        public void RestartLevel()
        {
            if (levels.Count == 0) return;

            StartLevel(currentLevelIndex);
        }

        private void OnNextLevelRequested(NextLevelRequestedEvent _) => NextLevel();
        private void OnRestartLevelRequested(RestartLevelRequestedEvent _) => RestartLevel();
    }
}