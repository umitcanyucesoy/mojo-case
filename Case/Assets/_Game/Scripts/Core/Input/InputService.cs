using _Game.Scripts.Events;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Game.Scripts.Core.Input
{
    public class InputService : IInputService
    {
        private readonly UnityEngine.Camera    _camera;
        private readonly LayerMask _unitLayer;
        private bool _enabled = true;

        public InputService(UnityEngine.Camera camera, LayerMask unitLayer)
        {
            _camera    = camera;
            _unitLayer = unitLayer;

            ListenLoop().Forget();
        }

        public void SetEnabled(bool enabled) => _enabled = enabled;

        private async UniTask ListenLoop()
        {
            while (true)
            {
                await UniTask.WaitUntil(() =>
                    _enabled && UnityEngine.Input.GetMouseButtonDown(0));

                if (!_camera) continue;

                var ray = _camera.ScreenPointToRay(UnityEngine.Input.mousePosition);
                if (!Physics.Raycast(ray, out var hit, 100f, _unitLayer)) continue;

                var unit = hit.collider.GetComponentInParent<Unit.Unit>();
                if (!unit) continue;

                EventBus.Publish(new UnitClickedEvent { unit = unit });
            }
        }
    }
}
