using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Enums;
using UnityEngine;

namespace _Game.Scripts.Core.Grid
{
    public class GridService : IGridService
    {
        private readonly TileData _tileData;

        private Tile[,]   _grid;
        private Transform _root;

        public int Width  => _grid?.GetLength(0) ?? 0;
        public int Height => _grid?.GetLength(1) ?? 0;

        public GridService(TileData tileData)
        {
            _tileData = tileData;
        }

        public Tile GetTile(int x, int y) => _grid[x, y];

        public void BuildGrid(LevelData levelData)
        {
            if (_root) Object.Destroy(_root.gameObject);

            _root = new GameObject("[Grid]").transform;

            var width    = levelData.Width;
            var height   = levelData.Height;
            var cellSize = _tileData.cellSize;

            _grid = new Tile[width, height];

            for (var x = 0; x < width; x++)
            {
                for (var y = 0; y < height; y++)
                {
                    var color = levelData.GetColor(x, y);
                    if (color == UnitColor.None)
                        continue;

                    var go = Object.Instantiate(_tileData.tilePrefab, _root);
                    go.transform.localPosition = new Vector3(x * cellSize, 0f, y * cellSize);

                    if (go.TryGetComponent<Tile>(out var tile))
                        tile.Initialize(x, y);

                    _grid[x, y] = tile;
                }
            }
        }

        public bool HasFreeNeighbor(int x, int y)
        {
            if (y == 0) return true;

            if (IsTraversable(x, y - 1)) return true;
            if (IsTraversable(x - 1, y)) return true;
            if (IsTraversable(x + 1, y)) return true;
            if (IsTraversable(x, y + 1)) return true;

            return false;
        }

        private bool IsTraversable(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return false;
            var tile = _grid[x, y];
            return tile != null && tile.IsEmpty;
        }
    }
}
