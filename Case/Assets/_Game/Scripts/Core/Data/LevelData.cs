using _Game.Scripts.Core.Enums;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Level Data", fileName = "LevelData")]
    public class LevelData : SerializedScriptableObject
    {
        [OdinSerialize]
        [TableMatrix(SquareCells = true, HorizontalTitle = "X →", VerticalTitle = "↓ Y")]
        private TileType[,] _layout = new TileType[5, 5];

        public int Width  => _layout?.GetLength(0) ?? 0;
        public int Height => _layout?.GetLength(1) ?? 0;

        public TileType GetTileType(int x, int y) => _layout[x, y];
    }
}
