using UnityEngine;

namespace _Game.Scripts.Core.Slot
{
    public class Slot : MonoBehaviour
    {
        public Unit.Unit CurrentUnit { get; private set; }
        public bool IsEmpty => !CurrentUnit;

        public void SetUnit(Unit.Unit unit) => CurrentUnit = unit;
        public void ClearUnit() => CurrentUnit = null;
    }
}
