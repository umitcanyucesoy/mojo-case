using _Game.Scripts.Core.StateMachine;
using UnityEngine;

namespace _Game.Scripts.Core.Unit.States
{
    public class UnitJumpState : IState<Unit>
    {
        public static readonly UnitJumpState Instance = new();

        private static readonly int JumpHash = Animator.StringToHash("Jump"); 
        private const float CrossFadeDuration = 0.1f;

        private UnitJumpState() { }

        public void Enter(Unit unit)
        {
            if (unit.animator != null)
                unit.animator.CrossFade(JumpHash, CrossFadeDuration);
        }

        public void Exit(Unit unit) { }
    }
}