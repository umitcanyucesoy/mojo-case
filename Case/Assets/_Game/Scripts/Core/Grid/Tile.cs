using UnityEngine;

namespace _Game.Scripts.Core.Grid
{
    public class Tile : MonoBehaviour
    {
        public int x;
        public int y;

        public void Initialize(int cellX, int cellY)
        {
            x = cellX;
            y = cellY;
            gameObject.name = $"Tile_{cellX}_{cellY}";
        }
    }
}
