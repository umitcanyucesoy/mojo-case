using UnityEngine;

namespace _Game.Scripts.Core.Slot
{
    public class SlotController : MonoBehaviour, ISlotController
    {
        [SerializeField] private Slot[] slots = new Slot[7];

        private int _filledCount;

        public bool IsFull => _filledCount >= slots.Length;

        public bool TryPlaceUnit(Unit.Unit unit)
        {
            if (IsFull) return false;

            var emptyIndex = -1;
            for (var i = 0; i < slots.Length; i++)
            {
                if (Equals(slots[i].CurrentUnit, unit)) return false;
                if (slots[i].IsEmpty && emptyIndex == -1) emptyIndex = i;
            }

            if (emptyIndex == -1) return false;

            var slot = slots[emptyIndex];
            slot.SetUnit(unit);
            unit.transform.position = slot.transform.position;
            _filledCount++;
            return true;
        }

        public void Clear()
        {
            for (var i = 0; i < slots.Length; i++)
                slots[i].ClearUnit();

            _filledCount = 0;
        }
    }
}
