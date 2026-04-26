using System.Collections.Generic;
using System.Threading;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Enums;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Core.Pool;
using _Game.Scripts.Core.Slot;
using _Game.Scripts.Core.Unit.States;
using _Game.Scripts.Events;
using _Game.Scripts.Service;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _Game.Scripts.Core.Unit
{
    public class UnitController : MonoBehaviour, IUnitController
    {
        [SerializeField] private UnitData _unitData;

        private readonly List<Unit> _activeUnits = new();

        private IPoolService    _pool;
        private IGridService    _grid;
        private ISlotController _slots;

        private void OnEnable()  => EventBus.Subscribe<UnitClickedEvent>(OnUnitClicked);
        private void OnDisable() => EventBus.Unsubscribe<UnitClickedEvent>(OnUnitClicked);

        public void Initialize(ISlotController slotController)
        {
            _slots = slotController;
        }

        private void OnUnitClicked(UnitClickedEvent e)
        {
            var unit = e.unit;
            if (_grid == null || _slots == null) return;
            if (!unit.IsIdle) return;

            if (!_grid.TryFindExitPath(unit.x, unit.y, out var path)) return;
            if (!_slots.TryReserveSlot(unit, out var slot)) return;

            _grid.GetTile(unit.x, unit.y)?.ClearUnit();

            MoveUnit(unit, path, slot).Forget();
        }

        private async UniTask MoveUnit(Unit unit, List<Vector2Int> path, Slot.Slot slot)
        {
            var token = unit.Token;
            var speed = _unitData.moveSpeed;

            unit.ChangeState(UnitRunState.Instance);

            var points = new Vector3[path.Count + 1];
            for (var i = 0; i < path.Count; i++)
            {
                var tile = _grid.GetTile(path[i].x, path[i].y);
                points[i] = tile != null ? tile.transform.position : unit.transform.position;
            }
            points[path.Count] = slot.transform.position;

            var tween = unit.transform
                .DOPath(points, speed, PathType.Linear)
                .SetSpeedBased(true)
                .SetEase(Ease.Linear)
                .SetLookAt(0.01f, Vector3.back, Vector3.up);

            using (token.Register(() => tween.Kill()))
            {
                await tween.AsyncWaitForCompletion();
            }

            if (token.IsCancellationRequested) return;
            unit.ChangeState(UnitSlottedState.Instance);

            var rotateTween = unit.transform.DORotateQuaternion(slot.transform.rotation, 0.15f);
            using (token.Register(() => rotateTween.Kill()))
            {
                await rotateTween.AsyncWaitForCompletion();
            }
        }

        public void SpawnUnits(LevelData levelData)
        {
            _pool ??= ServiceLocator.Get<IPoolService>();
            _grid ??= ServiceLocator.Get<IGridService>();

            DespawnAll();

            for (var x = 0; x < levelData.Width; x++)
            {
                for (var y = 0; y < levelData.Height; y++)
                {
                    var color = levelData.GetColor(x, y);
                    if (color == UnitColor.None) continue;

                    var unit = _pool.Get<Unit>(_unitData.unitPrefab);
                    var tile = _grid.GetTile(x, y);

                    unit.transform.position = tile.transform.position;
                    unit.Initialize(color, x, y, _unitData.GetMaterial(color));

                    tile.SetUnit(unit);
                    _activeUnits.Add(unit);
                }
            }
        }

        public void DespawnAll()
        {
            if (_pool == null) return;

            for (var i = 0; i < _activeUnits.Count; i++)
                _pool.Release(_activeUnits[i].gameObject);

            _activeUnits.Clear();
        }
    }
}
