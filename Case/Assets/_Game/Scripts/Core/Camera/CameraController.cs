using _Game.Scripts.Events;
using UnityEngine;

namespace _Game.Scripts.Core.Camera
{
    public class CameraController : MonoBehaviour, ICameraController
    {
        [SerializeField] private new UnityEngine.Camera camera;
        [SerializeField] private int   widthThreshold  = 8;
        [SerializeField] private int   heightThreshold = 9;
        [SerializeField] private float sizeIncrement   = 1f;

        private float _baseSize;
        private bool  _captured;

        private void OnEnable()
        {
            CaptureBaseSize();
            EventBus.Subscribe<LevelStartedEvent>(OnLevelStarted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
        }

        public void ApplyForLevel(int width, int height)
        {
            if (!camera) return;
            CaptureBaseSize();

            var wSteps = Mathf.Max(0, width  - widthThreshold  + 1);
            var hSteps = Mathf.Max(0, height - heightThreshold + 1);
            var steps  = Mathf.Max(wSteps, hSteps);

            camera.orthographicSize = _baseSize + steps * sizeIncrement;
        }

        private void OnLevelStarted(LevelStartedEvent e)
        {
            if (!e.levelData) return;
            ApplyForLevel(e.levelData.Width, e.levelData.Height);
        }

        private void CaptureBaseSize()
        {
            if (_captured || !camera) return;
            _baseSize = camera.orthographicSize;
            _captured = true;
        }
    }
}
