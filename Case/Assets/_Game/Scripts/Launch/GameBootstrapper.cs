using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.GameFlow;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Core.Input;
using _Game.Scripts.Core.Level;
using _Game.Scripts.Core.Match;
using _Game.Scripts.Core.Particle;
using _Game.Scripts.Core.Pool;
using _Game.Scripts.Core.Save;
using _Game.Scripts.Core.Slot;
using _Game.Scripts.Core.UI;
using _Game.Scripts.Core.Unit;
using _Game.Scripts.Service;
using UnityEngine;

namespace _Game.Scripts.Launch
{
    public class GameBootstrapper : MonoBehaviour
    {
        [Header("Configs")]
        [SerializeField] private TileData tileData;
        [SerializeField] private PoolData poolData;
        [SerializeField] private ParticleData particleData;

        [Header("Input")]
        [SerializeField] private new Camera    camera;
        [SerializeField] private LayerMask unitLayer;

        [Header("Controllers")]
        [SerializeField] private LevelController     levelController;
        [SerializeField] private UnitController      unitController;
        [SerializeField] private SlotController      slotController;
        [SerializeField] private MatchController     matchController;
        [SerializeField] private GameFlowController  gameFlowController;

        private ILevelController _levelController;
        private IUnitController _unitController;
        private ISlotController _slotController;
        private IMatchController _matchController;
        private IGameFlowController _gameFlowController;

        private void Awake()
        {
            RegisterServices();
            Setup();
        }

        private void Start()
        {
            levelController.StartLevel();
        }

        private void RegisterServices()
        {
            ServiceLocator.Register<ISaveService>(new SaveService());
            var poolService = new PoolService(poolData);
            ServiceLocator.Register<IPoolService>(poolService);
            ServiceLocator.Register<IGridService>(new GridService(tileData));
            ServiceLocator.Register<IInputService>(new InputService(camera, unitLayer));
            ServiceLocator.Register<IParticleService>(new ParticleService(particleData, poolService));

            _levelController = levelController;
            _unitController = unitController;
            _slotController = slotController;
            _matchController = matchController;
            _gameFlowController = gameFlowController;
        }

        private void Setup()
        {
            _unitController.Initialize(_slotController);
            _matchController.Initialize(_slotController);
            _levelController.Initialize(_unitController);
            _gameFlowController.Initialize(_slotController);
        }
    }
}
