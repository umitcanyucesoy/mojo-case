using System.Collections.Generic;
using System.Threading;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Enums;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Core.Particle;
using _Game.Scripts.Core.Pool;
using _Game.Scripts.Core.Slot;
using _Game.Scripts.Core.Unit.States;
using _Game.Scripts.Events;
using _Game.Scripts.Service;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using LevelData = _Game.Scripts.Core.Data.LevelData;

namespace _Game.Scripts.Core.Unit
{
    public class UnitController : MonoBehaviour, IUnitController
    {
        [SerializeField] private UnitData unitData;

        private readonly List<Unit> _activeUnits = new();

        private IPoolService     _pool;
        private IGridService     _grid;
        private IParticleService _particles;
        private ISlotController  _slots;
        private int              _inFlightCount;

        private void OnEnable()
        {
            EventBus.Subscribe<UnitClickedEvent>(OnUnitClicked);
            EventBus.Subscribe<UnitShiftedEvent>(OnUnitShifted);
            EventBus.Subscribe<UnitsMatchedEvent>(OnUnitsMatched);
            EventBus.Subscribe<LevelStartedEvent>(OnLevelStarted);
            EventBus.Subscribe<BoardEvaluatedEvent>(OnBoardEvaluated);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<UnitClickedEvent>(OnUnitClicked);
            EventBus.Unsubscribe<UnitShiftedEvent>(OnUnitShifted);
            EventBus.Unsubscribe<UnitsMatchedEvent>(OnUnitsMatched);
            EventBus.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
            EventBus.Unsubscribe<BoardEvaluatedEvent>(OnBoardEvaluated);
        }

        public void Initialize(ISlotController slotController)
        {
            _slots = slotController;
        }

        private void OnUnitShifted(UnitShiftedEvent e) => ShiftUnitVisual(e.unit, e.slot).Forget();
        private void OnUnitsMatched(UnitsMatchedEvent e) => MatchVisualsAsync(e).Forget();
        private void OnLevelStarted(LevelStartedEvent _) => RefreshOutlines();
        private void OnBoardEvaluated(BoardEvaluatedEvent _) => RefreshOutlines();

        private void OnUnitClicked(UnitClickedEvent e)
        {
            var unit = e.unit;
            if (_grid == null || _slots == null) return;
            if (!unit.IsIdle) return;

            bool hasPath = _grid.TryFindExitPath(unit.x, unit.y, out var path);

            if (unit.IsHidden || !hasPath)
            {
                ShakeUnit(unit);
                return;
            }

            if (!_slots.TryReserveSlot(unit, out var slot)) return;

            _grid.GetTile(unit.x, unit.y)?.ClearUnit();

            RevealHiddenNeighbors(unit);

            MoveUnit(unit, path, slot).Forget();
            RefreshOutlines();
        }

        private void RevealHiddenNeighbors(Unit unit)
        {
            TryRevealAt(unit.x + 1, unit.y);
            TryRevealAt(unit.x - 1, unit.y);
            TryRevealAt(unit.x, unit.y + 1);
            TryRevealAt(unit.x, unit.y - 1);
        }

        private void TryRevealAt(int x, int y)
        {
            if (x < 0 || x >= _grid.Width || y < 0 || y >= _grid.Height) return;

            var tile = _grid.GetTile(x, y);
            if (!tile) return;

            var neighbor = tile.CurrentUnit;
            if (!neighbor || !neighbor.IsHidden) return;

            _particles?.Play(ParticleId.HiddenVFX, neighbor.transform.position);
            neighbor.SetHidden(false);

            RevealJumpAsync(neighbor).Forget();
        }

        private async UniTask MoveUnit(Unit unit, List<Vector2Int> path, Slot.Slot slot)
        {
            var token = unit.Token;
            var speed = unitData.moveSpeed;

            unit.ChangeState(UnitRunState.Instance);
            var tr = unit.transform;

            var trail = _particles?.Play(ParticleId.UnitMoveVFX, tr, unitData.GetTintColor(unit.color));

            try
            {
                var gridLeg = new Vector3[path.Count];
                for (var i = 0; i < path.Count; i++)
                {
                    var tile = _grid.GetTile(path[i].x, path[i].y);
                    gridLeg[i] = tile ? tile.transform.position : tr.position;
                }

                var exitPos = path.Count > 0 ? gridLeg[path.Count - 1] : tr.position;

                if (path.Count > 0)
                {
                    var gridTween = tr.DOPath(gridLeg, speed, PathType.Linear)
                        .SetSpeedBased(true)
                        .SetEase(Ease.Linear)
                        .SetLookAt(0.01f, Vector3.back, Vector3.up);

                    await AwaitTween(gridTween, token);

                    if (token.IsCancellationRequested) return;
                }

                var targetPositions = new List<Vector3>();
                float xDelta = Mathf.Abs(exitPos.x - slot.transform.position.x);
                float curveMultiplier = Mathf.Clamp(xDelta * 0.5f, 1f, 2f);
                Vector3 tileOffset = Vector3.back * (unitData.gridOffsetAmount * curveMultiplier);
                Vector3 slotOffsetAmount = Vector3.forward * (unitData.slotOffsetAmount * curveMultiplier);

                targetPositions.Add(exitPos + tileOffset);
                targetPositions.Add(slot.transform.position + slotOffsetAmount);
                targetPositions.Add(slot.transform.position);

                var pathTween = tr.DOPath(targetPositions.ToArray(), speed, PathType.CatmullRom, PathMode.Full3D, 50, Color.black)
                    .SetEase(Ease.Linear)
                    .SetSpeedBased(true)
                    .SetLookAt(0.01f, Vector3.back, Vector3.up);

                await AwaitTween(pathTween, token);
                if (token.IsCancellationRequested) return;

                tr.position = slot.transform.position;
                var rotateTween = tr.DOLocalRotate(Vector3.zero, 0.1f);

                await AwaitTween(rotateTween, token);
                if (token.IsCancellationRequested) return;

                unit.ChangeState(UnitSlottedState.Instance);

                _particles?.Stop(trail);
                trail = null;

                EventBus.Publish(new UnitSlottedEvent { unit = unit });
            }
            finally
            {
                if (trail) _pool.Release(trail);
            }
        }

        private async UniTask RevealJumpAsync(Unit unit)
        {
            unit.CancelAndResetToken();
            var token = unit.Token;

            unit.ChangeState(UnitJumpState.Instance);
            var startY = unit.transform.position.y;
            var riseAmount = 0.6f;
            var halfDuration = 0.25f;

            var riseTween = unit.transform.DOMoveY(startY + riseAmount, halfDuration)
                .SetEase(Ease.OutQuad);
            
            await AwaitTween(riseTween, token);
            if (token.IsCancellationRequested) return;

            var fallTween = unit.transform.DOMoveY(startY, halfDuration)
                .SetEase(Ease.InQuad);
                
            await AwaitTween(fallTween, token);
            if (token.IsCancellationRequested) return;

            unit.ChangeState(UnitIdleState.Instance);
            RefreshOutlines();
        }

        private async UniTask ShiftUnitVisual(Unit unit, Slot.Slot slot)
        {
            unit.CancelAndResetToken();
            var token = unit.Token; 
            
            unit.transform.DOLocalRotate(Vector3.zero, 0.1f);
            
            var jumpTween = unit.transform.DOJump(
                    slot.transform.position, 
                    unitData.shiftJumpPower, 
                    unitData.shiftNumJumps, 
                    unitData.shiftDuration)
                .SetEase(Ease.OutQuad);

            await AwaitTween(jumpTween, token);
            
            if (token.IsCancellationRequested) return;
            
            unit.transform.position = slot.transform.position;
            unit.ChangeState(UnitSlottedState.Instance);
            
            EventBus.Publish(new UnitSlottedEvent { unit = unit });
        }

        private async UniTask MatchVisualsAsync(UnitsMatchedEvent e)
        {
            var u1 = e.unit1;
            var u2 = e.unit2;
            var u3 = e.unit3;

            u1.transform.DOKill();
            u2.transform.DOKill();
            u3.transform.DOKill();

            u1.ChangeState(UnitJumpState.Instance);
            u2.ChangeState(UnitJumpState.Instance);
            u3.ChangeState(UnitJumpState.Instance);

            var centerPos = u2.transform.position;
            var elevatedCenterPos = centerPos + (Vector3.up * unitData.matchRiseAmount); 

            var r1 = u1.transform.DOMoveY(
                u1.transform.position.y + unitData.matchRiseAmount, unitData.matchRiseDuration)
                .SetEase(Ease.OutQuad);
            var r2 = u2.transform.DOMoveY(
                u2.transform.position.y + unitData.matchRiseAmount, unitData.matchRiseDuration)
                .SetEase(Ease.OutQuad);
            var r3 = u3.transform.DOMoveY
                    (u3.transform.position.y + unitData.matchRiseAmount, unitData.matchRiseDuration)
                .SetEase(Ease.OutQuad);

            await UniTask.WhenAll(
                AwaitTween(r1, u1.Token),
                AwaitTween(r2, u2.Token),
                AwaitTween(r3, u3.Token)
            );

            if (u1.Token.IsCancellationRequested || u2.Token.IsCancellationRequested || u3.Token.IsCancellationRequested) return;

            var matchTint = unitData.GetTintColor(u2.color);
            var star = _particles?.Play(ParticleId.StarExplosion, u2.transform, matchTint);
            var pop  = _particles?.Play(ParticleId.UnitMatchPop, u2.transform, matchTint);
            if (star) star.transform.SetParent(null, true);
            if (pop)  pop.transform.SetParent(null, true);

            var m1 = u1.transform.DOMove(
                elevatedCenterPos, unitData.matchMergeDuration).SetEase(Ease.InBack);
            var m3 = u3.transform.DOMove(
                elevatedCenterPos, unitData.matchMergeDuration).SetEase(Ease.InBack);
            
            await UniTask.WhenAll(
                AwaitTween(m1, u1.Token),
                AwaitTween(m3, u3.Token)
            );

            u1.transform.localScale = Vector3.one;
            u2.transform.localScale = Vector3.one;
            u3.transform.localScale = Vector3.one;

            _activeUnits.Remove(u1);
            _activeUnits.Remove(u2);
            _activeUnits.Remove(u3);

            _pool.Release(u1.gameObject);
            _pool.Release(u2.gameObject);
            _pool.Release(u3.gameObject);
        }

        public void SpawnUnits(LevelData levelData)
        {
            _pool ??= ServiceLocator.Get<IPoolService>();
            _grid ??= ServiceLocator.Get<IGridService>();
            _particles ??= ServiceLocator.Get<IParticleService>();

            DespawnAll();

            for (var x = 0; x < levelData.Width; x++)
            {
                for (var y = 0; y < levelData.Height; y++)
                {
                    var color = levelData.GetColor(x, y);
                    if (color == UnitColor.None) continue;

                    var unit = _pool.Get<Unit>(unitData.unitPrefab);
                    var tile = _grid.GetTile(x, y);

                    unit.transform.position = tile.transform.position;
                    unit.Initialize(color, x, y, unitData.GetMaterial(color), unitData.outlineMaterial);
                    unit.SetHidden(levelData.IsHidden(x, y));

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

        private void ShakeUnit(Unit unit)
        {
            unit.transform.DOKill(true);
            unit.transform.DOPunchRotation(new Vector3(0, 0, 7f), 0.3f, vibrato: 10, elasticity: 1f);
        }

        private void RefreshOutlines()
        {
            if (_grid == null) return;

            for (var i = 0; i < _activeUnits.Count; i++)
            {
                var unit = _activeUnits[i];
                if (!unit) continue;
                if (!unit.IsIdle) continue;
                if (unit.IsHidden) continue;
                if (!_grid.TryFindExitPath(unit.x, unit.y, out _)) continue;

                unit.SetOutline();
            }
        }

        private static async UniTask AwaitTween(Tween tween, CancellationToken token)
        {
            using (token.Register(() => tween.Kill()))
            {
                await tween.AsyncWaitForCompletion();
            }
        }
    }
}
