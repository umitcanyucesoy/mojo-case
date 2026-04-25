using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Grid;
using _Game.Scripts.Core.Level;
using _Game.Scripts.Core.Pool;
using _Game.Scripts.Core.Unit;
using _Game.Scripts.Service;
using UnityEngine;

namespace _Game.Scripts.Launch
{
    public class GameBootstrapper : MonoBehaviour
    {
        [Header("Configs")]
        [SerializeField] private TileData _tileData;
        [SerializeField] private PoolData _poolData;

        [Header("Controllers")]
        [SerializeField] private LevelController _levelController;
        [SerializeField] private UnitController  _unitController;

        private void Awake()
        {
            RegisterServices();
            WireControllers();
        }

        private void Start()
        {
            _levelController.StartLevel();
        }

        private void RegisterServices()
        {
            ServiceLocator.Register<IPoolService>(new PoolService(_poolData));
            ServiceLocator.Register<IGridService>(new GridService(_tileData));
        }

        private void WireControllers()
        {
            _levelController.Initialize(_unitController);
        }
    }
}
