using _Game.Scripts.Core.StateMachine;
using UnityEngine;

namespace _Game.Scripts.Core.Unit.States
{
    public class UnitSlottedState : IState<Unit>
    {
        public static readonly UnitSlottedState Instance = new();

        private static readonly int IdleHash = Animator.StringToHash("Idle");
        private const float CrossFadeDuration = 0.1f;

        private UnitSlottedState() { }

        public void Enter(Unit unit)
        {
            unit.animator.CrossFade(IdleHash, CrossFadeDuration);
        }

        public void Exit(Unit unit) { }
    }
}
