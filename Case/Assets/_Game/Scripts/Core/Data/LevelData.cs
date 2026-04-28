using System.Collections.Generic;
using _Game.Scripts.Core.Enums;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Level Data", fileName = "Level_")]
    public partial class LevelData : SerializedScriptableObject
    {
        [SerializeField, OnValueChanged(nameof(ResizeLayout))]
        private int width = 5;
        [SerializeField, OnValueChanged(nameof(ResizeLayout))]
        private int height = 5;

        [OdinSerialize]
        [TableMatrix(SquareCells = true, DrawElementMethod = nameof(DrawCell), HorizontalTitle = "X", VerticalTitle = "Y")]
        private UnitColor[,] _layout = new UnitColor[5, 5];

        [OdinSerialize, HideInInspector]
        private HashSet<Vector2Int> _hiddenCells = new();

        public int Width  => width;
        public int Height => height;

        public UnitColor GetColor(int x, int y)
        {
            var flippedY = height - 1 - y;
            return _layout[x, flippedY];
        }

        public bool IsHidden(int x, int y)
        {
            if (_hiddenCells == null || _hiddenCells.Count == 0) return false;
            var flippedY = height - 1 - y;
            return _hiddenCells.Contains(new Vector2Int(x, flippedY));
        }

        private void ResizeLayout()
        {
            if (_layout != null
                && _layout.GetLength(0) == width
                && _layout.GetLength(1) == height) return;

            var newLayout = new UnitColor[width, height];

            if (_layout != null)
            {
                var copyW = Mathf.Min(width,  _layout.GetLength(0));
                var copyH = Mathf.Min(height, _layout.GetLength(1));

                for (var x = 0; x < copyW; x++)
                    for (var y = 0; y < copyH; y++)
                        newLayout[x, y] = _layout[x, y];
            }

            _layout = newLayout;

            _hiddenCells?.RemoveWhere(p => p.x >= width || p.y >= height);
        }
    }
}
