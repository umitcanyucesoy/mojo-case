using System.Collections.Generic;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Service;
using UnityEngine;

namespace _Game.Scripts.Core.Level
{
    public class LevelController : MonoBehaviour, ILevelController
    {
        [SerializeField] private List<LevelData> levels = new();
        [SerializeField] private int currentLevelIndex;

        public int CurrentLevelIndex => currentLevelIndex;
        public void StartLevel() => StartLevel(currentLevelIndex);
        
        public void StartLevel(int index)
        {
            currentLevelIndex = index;

            var gridService = ServiceLocator.Get<IGridService>();
            gridService.BuildGrid(levels[index]);
        }
    }
}
