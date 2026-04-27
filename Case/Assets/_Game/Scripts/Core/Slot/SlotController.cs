using System.Collections.Generic;
using _Game.Scripts.Events;
using UnityEngine;

namespace _Game.Scripts.Core.Slot
{
    public class SlotController : MonoBehaviour, ISlotController
    {
        [SerializeField] private Slot[] slots = new Slot[7];

        private int _filledCount;

        public bool IsFull => _filledCount >= slots.Length;
        public IReadOnlyList<Slot> Slots => slots;
        public int FilledCount => _filledCount;

        private void OnEnable()
        {
            EventBus.Subscribe<LevelStartedEvent>(OnLevelStarted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
        }

        private void OnLevelStarted(LevelStartedEvent _) => Clear();

        public void RemoveMatchedAndShift(int startIndex)
        {
            for (int i = 0; i < 3; i++)
            {
                slots[startIndex + i].ClearUnit();
            }

            for (int i = startIndex + 3; i < _filledCount; i++)
            {
                var unitToShift = slots[i].CurrentUnit;
                var targetSlot = slots[i - 3];

                targetSlot.SetUnit(unitToShift); 
                slots[i].ClearUnit();            

                EventBus.Publish(new UnitShiftedEvent
                {
                    unit = unitToShift,
                    slot = targetSlot
                });
            }

            _filledCount -= 3;
        }

        public bool TryReserveSlot(Unit.Unit unit, out Slot slot)
        {
            slot = null;
            if (IsFull) return false;

            int targetIndex = _filledCount; 
            for (int i = _filledCount - 1; i >= 0; i--)
            {
                if (slots[i].CurrentUnit && slots[i].CurrentUnit.color == unit.color)
                {
                    targetIndex = i + 1;
                    break;
                }
            }

            for (int i = _filledCount - 1; i >= targetIndex; i--)
            {
                var unitToShift = slots[i].CurrentUnit;
                var nextSlot = slots[i + 1];

                nextSlot.SetUnit(unitToShift);
                slots[i].ClearUnit();         

                EventBus.Publish(new UnitShiftedEvent
                {
                    unit = unitToShift,
                    slot = nextSlot
                });
            }

            slot = slots[targetIndex];
            slot.SetUnit(unit);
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