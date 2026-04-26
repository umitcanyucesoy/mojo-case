using UnityEngine;

namespace _Game.Scripts.Core.Grid
{
    public class Tile : MonoBehaviour
    {
        public int x;
        public int y;

        public Unit.Unit CurrentUnit { get; private set; }
        public bool  IsEmpty => !CurrentUnit;

        public void Initialize(int cellX, int cellY)
        {
            x = cellX;
            y = cellY;
            gameObject.name = $"Tile_{cellX}_{cellY}";
        }

        public void SetUnit(Unit.Unit unit) => CurrentUnit = unit;
        public void ClearUnit() => CurrentUnit = null;
    }
}
