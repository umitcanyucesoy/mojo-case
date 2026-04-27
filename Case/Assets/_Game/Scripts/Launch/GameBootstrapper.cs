using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.GameFlow;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Core.Input;
using _Game.Scripts.Core.Level;
using _Game.Scripts.Core.Match;
using _Game.Scripts.Core.Pool;
using _Game.Scripts.Core.Slot;
using _Game.Scripts.Core.UI;
using _Game.Scripts.Core.Unit;
using _Game.Scripts.Service;
using _Game.Scripts.UI;
using UnityEngine;

namespace _Game.Scripts.Launch
{
    public class GameBootstrapper : MonoBehaviour
    {
        [Header("Configs")]
        [SerializeField] private TileData _tileData;
        [SerializeField] private PoolData _poolData;

        [Header("Input")]
        [SerializeField] private new Camera    camera;
        [SerializeField] private LayerMask _unitLayer;

        [Header("Controllers")]
        [SerializeField] private LevelController     _levelController;
        [SerializeField] private UnitController      _unitController;
        [SerializeField] private SlotController      _slotController;
        [SerializeField] private MatchController     _matchController;
        [SerializeField] private GameFlowController  _gameFlowController;
        [SerializeField] private UIController        _uiController;

        private void Awake()
        {
            RegisterServices();
            Setup();
        }

        private void Start()
        {
            _levelController.StartLevel();
        }

        private void RegisterServices()
        {
            ServiceLocator.Register<IPoolService>(new PoolService(_poolData));
            ServiceLocator.Register<IGridService>(new GridService(_tileData));
            ServiceLocator.Register<IInputService>(new InputService(camera, _unitLayer));
        }

        // Setup metodu içerisinde initialize edin:
        private void Setup()
        {
            _unitController.Initialize(_slotController);
            _matchController.Initialize(_slotController); // YENİ EKLENDİ
            _levelController.Initialize(_unitController);
        }
    }
}
