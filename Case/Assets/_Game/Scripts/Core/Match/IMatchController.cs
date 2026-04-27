using _Game.Scripts.Core.Slot;
using UnityEngine;

namespace _Game.Scripts.Core.Match
{
    public interface IMatchController
    {
        public void Initialize(ISlotController slotController);
    }
}