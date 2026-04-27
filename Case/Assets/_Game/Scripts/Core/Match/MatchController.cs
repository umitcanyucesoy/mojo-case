using _Game.Scripts.Core.Slot;
using _Game.Scripts.Events;
using UnityEngine;

namespace _Game.Scripts.Core.Match
{
    public class MatchController : MonoBehaviour, IMatchController
    {
        private ISlotController _slotController;

        public void Initialize(ISlotController slotController)
        {
            _slotController = slotController;
        }

        private void OnEnable() => EventBus.Subscribe<UnitSlottedEvent>(OnUnitSlotted);
        private void OnDisable() => EventBus.Unsubscribe<UnitSlottedEvent>(OnUnitSlotted);

        private void OnUnitSlotted(UnitSlottedEvent e)
        {
            CheckForMatches();
            EventBus.Publish(new BoardEvaluatedEvent());
        }

        private void CheckForMatches()
        {
            var slots = _slotController.Slots;
            int filledCount = _slotController.FilledCount;

            for (int i = 0; i <= filledCount - 3; i++)
            {
                var u1 = slots[i].CurrentUnit;
                var u2 = slots[i + 1].CurrentUnit;
                var u3 = slots[i + 2].CurrentUnit;

                if (u1 && u2 && u3)
                {
                    if (u1.color == u2.color && u2.color == u3.color)
                    {
                        if (u1.IsSlotted && u2.IsSlotted && u3.IsSlotted)
                        {
                            _slotController.RemoveMatchedAndShift(i);
                            EventBus.Publish(new UnitsMatchedEvent { unit1 = u1, unit2 = u2, unit3 = u3 });

                            break;
                        }
                    }
                }
            }
        }
    }
}