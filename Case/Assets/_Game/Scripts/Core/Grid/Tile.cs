using _Game.Scripts.Core.Enums;
using UnityEngine;

namespace _Game.Scripts.Core.Grid
{
    public class Tile : MonoBehaviour
    {
        public int x;
        public int y;
        public TileType type;

        public void Initialize(TileType tileType, int cellX, int cellY)
        {
            type = tileType;
            x = cellX;
            y = cellY;
            gameObject.name = $"Tile_{cellX}_{y}";
        }
    }
}
