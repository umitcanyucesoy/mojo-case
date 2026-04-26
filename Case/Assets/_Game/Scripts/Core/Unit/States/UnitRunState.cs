using _Game.Scripts.Core.StateMachine;
using UnityEngine;

namespace _Game.Scripts.Core.Unit.States
{
    public class UnitRunState : IState<Unit>
    {
        public static readonly UnitRunState Instance = new();

        private static readonly int RunHash = Animator.StringToHash("Run");
        private const float CrossFadeDuration = 0.1f;

        private UnitRunState() { }

        public void Enter(Unit unit)
        {
            unit.animator.CrossFade(RunHash, CrossFadeDuration);
        }

        public void Exit(Unit unit) { }
    }
}
