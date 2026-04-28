using System.Threading;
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
        [SerializeField] private GameObject hiddenBox;
        public int       x;
        public int       y;
        public UnitColor color;
        public Animator  animator;

        public bool IsHidden { get; private set; }

        private StateMachine<Unit>      _fsm;
        private CancellationTokenSource _cts;
        private Material _baseMaterial;
        private Material _outlineMaterial;
        private bool     _outlineActive;

        public CancellationToken Token => _cts?.Token ?? CancellationToken.None;

        private void Awake() => _fsm = new StateMachine<Unit>(this);

        public void Initialize(UnitColor unitColor, int cellX, int cellY, Material material, Material outlineMaterial)
        {
            color = unitColor;
            x     = cellX;
            y     = cellY;

            _baseMaterial    = material;
            _outlineMaterial = outlineMaterial;

            renderer.sharedMaterials = new[] { material };
            _outlineActive = false;

            gameObject.name = $"Unit_{cellX}_{cellY}_{unitColor}";

            _fsm.ChangeState(UnitIdleState.Instance);
        }

        public void SetHidden(bool hidden)
        {
            IsHidden = hidden;
            if (hiddenBox) hiddenBox.SetActive(hidden);
        }

        public void SetOutline()
        {
            if (_outlineActive) return;
            if (!_outlineMaterial) return;

            renderer.sharedMaterials = new[] { _baseMaterial, _outlineMaterial };
            _outlineActive = true;
        }

        private void ClearOutline()
        {
            if (!_outlineActive) return;

            renderer.sharedMaterials = new[] { _baseMaterial };
            _outlineActive = false;
        }

        public void ChangeState(IState<Unit> next) => _fsm.ChangeState(next);

        public bool IsIdle => _fsm.Current == UnitIdleState.Instance;
        public bool IsSlotted => _fsm.Current == UnitSlottedState.Instance;

        public void OnSpawn()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
        }

        public void OnDespawn()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            ClearOutline();
            SetHidden(false);
        }

        public void CancelAndResetToken()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
        }
    }
}
