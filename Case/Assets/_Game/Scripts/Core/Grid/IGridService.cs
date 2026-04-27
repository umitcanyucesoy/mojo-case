using System.Collections.Generic;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Level;
using _Game.Scripts.Service;
using UnityEngine;
using LevelData = _Game.Scripts.Core.Data.LevelData;

namespace _Game.Scripts.Core.Grid
{
    public interface IGridService : IService
    {
        public int Width  { get; }
        public int Height { get; }

        public Tile GetTile(int x, int y);
        public bool TryFindExitPath(int x, int y, out List<Vector2Int> path);
        public void BuildGrid(LevelData levelData);
    }
}
