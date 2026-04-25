using _Game.Scripts.Core.Data;
using _Game.Scripts.Service;
using UnityEngine;

namespace _Game.Scripts.Core.Pool
{
    public interface IPoolService : IService
    {
        public void RegisterPool(PoolData data);
        public void Prewarm(GameObject prefab, int count);

        public T Get<T>(GameObject prefab) where T : Component;
        public GameObject Get(GameObject prefab);

        public void Release(GameObject instance);
    }
}
