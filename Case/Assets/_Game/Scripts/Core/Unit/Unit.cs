using _Game.Scripts.Core.Enums;
using _Game.Scripts.Core.Pool;
using _Game.Scripts.Core.StateMachine;
using _Game.Scripts.Core.Unit.States;
using UnityEngine;

namespace _Game.Scripts.Core.Unit
{
    public class Unit : MonoBehaviour, IPoolable
    {
        [SerializeField] private new SkinnedMeshRenderer renderer;
        public int       x;
        public int       y;
        public UnitColor color;
        public Animator animator;

        private StateMachine<Unit> _fsm;

        private void Awake() => _fsm = new StateMachine<Unit>(this);

        public void Initialize(UnitColor unitColor, int cellX, int cellY, Material material)
        {
            color = unitColor;
            x     = cellX;
            y     = cellY;

            renderer.sharedMaterial = material;
            gameObject.name = $"Unit_{cellX}_{cellY}_{unitColor}";

            _fsm.ChangeState(UnitIdleState.Instance);
        }

        public void ChangeState(IState<Unit> next) => _fsm.ChangeState(next);

        public void OnSpawn()   { }
        public void OnDespawn() { }
    }
}
