using System.Collections.Generic;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Enums;
using UnityEngine;
using LevelData = _Game.Scripts.Core.Data.LevelData;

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

            var offsetX = (width - 1) * cellSize * 0.5f;
            _root.position = new Vector3(-offsetX, 0f, 0f);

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

        public bool TryFindExitPath(int x, int y, out List<Vector2Int> path)
        {
            path = null;
            if (!IsInBounds(x, y)) return false;

            var start = new Vector2Int(x, y);

            if (y == 0)
            {
                path = new List<Vector2Int>();
                return true;
            }

            var queue   = new Queue<Vector2Int>();
            var visited = new HashSet<Vector2Int>();
            var parent  = new Dictionary<Vector2Int, Vector2Int>();

            queue.Enqueue(start);
            visited.Add(start);

            var found = false;
            var endNode = default(Vector2Int);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.y == 0 && current != start)
                {
                    endNode = current;
                    found = true;
                    break;
                }

                TryExpand(current, new Vector2Int(current.x, current.y - 1), queue, visited, parent);
                TryExpand(current, new Vector2Int(current.x, current.y + 1), queue, visited, parent);
                TryExpand(current, new Vector2Int(current.x - 1, current.y), queue, visited, parent);
                TryExpand(current, new Vector2Int(current.x + 1, current.y), queue, visited, parent);
            }

            if (!found) return false;

            path = new List<Vector2Int>();
            var node = endNode;
            while (node != start)
            {
                path.Add(node);
                node = parent[node];
            }
            path.Reverse();
            return true;
        }

        private void TryExpand(Vector2Int from, Vector2Int to,
            Queue<Vector2Int> queue, HashSet<Vector2Int> visited, Dictionary<Vector2Int, Vector2Int> parent)
        {
            if (!IsTraversable(to.x, to.y)) return;
            if (!visited.Add(to)) return;

            parent[to] = from;
            queue.Enqueue(to);
        }

        private bool IsTraversable(int x, int y)
        {
            if (!IsInBounds(x, y)) return false;
            var tile = _grid[x, y];
            return tile != null && tile.IsEmpty;
        }

        private bool IsInBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
    }
}
