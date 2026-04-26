using _Game.Scripts.Core.StateMachine;
using UnityEngine;

namespace _Game.Scripts.Core.Unit.States
{
    public class UnitIdleState : IState<Unit>
    {
        public static readonly UnitIdleState Instance = new();

        private static readonly int IdleHash = Animator.StringToHash("Idle");
        private const float CrossFadeDuration = 0.1f;

        private UnitIdleState() { }

        public void Enter(Unit unit)
        {
            unit.animator.CrossFade(IdleHash, CrossFadeDuration);
        }

        public void Exit(Unit unit) { }
    }
}
