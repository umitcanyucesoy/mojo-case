using System.Collections.Generic;
using _Game.Scripts.Core.Data;
using UnityEngine;

namespace _Game.Scripts.Core.Pool
{
    public class PoolService : IPoolService
    {
        private readonly Dictionary<GameObject, PoolBucket> _pools          = new();
        private readonly Dictionary<GameObject, GameObject> _activeToPrefab = new();
        private readonly List<IPoolable>                    _poolableBuffer = new(4);

        private Transform _root;

        public PoolService(PoolData data = null)
        {
            EnsureRoot();
            if (data) RegisterPool(data);
        }

        public void RegisterPool(PoolData data)
        {
            if (!data) return;

            foreach (var entry in data.entries)
            {
                if (!entry.prefab) continue;
                Prewarm(entry.prefab, entry.prewarmCount);
            }
        }

        public void Prewarm(GameObject prefab, int count)
        {
            var bucket = EnsurePool(prefab);

            for (var i = 0; i < count; i++)
            {
                var go = Object.Instantiate(prefab, bucket.Container);
                go.SetActive(false);
                bucket.Available.Push(go);
            }
        }

        public T Get<T>(GameObject prefab) where T : Component
        {
            var go = Get(prefab);
            return go.TryGetComponent<T>(out var component) ? component : null;
        }

        public GameObject Get(GameObject prefab)
        {
            var bucket = EnsurePool(prefab);

            var instance = bucket.Available.Count > 0
                ? bucket.Available.Pop()
                : Object.Instantiate(prefab, bucket.Container);

            instance.SetActive(true);
            _activeToPrefab[instance] = prefab;

            NotifySpawn(instance);
            return instance;
        }

        public void Release(GameObject instance)
        {
            if (!instance) return;

            if (!_activeToPrefab.TryGetValue(instance, out var prefab))
            {
                Debug.LogWarning($"[PoolService] Release on non-pooled object: {instance.name}");
                Object.Destroy(instance);
                return;
            }

            NotifyDespawn(instance);

            var bucket = _pools[prefab];
            instance.SetActive(false);
            instance.transform.SetParent(bucket.Container);

            _activeToPrefab.Remove(instance);
            bucket.Available.Push(instance);
        }

        private void EnsureRoot()
        {
            if (_root) return;
            _root = new GameObject("[Pool]").transform;
        }

        private PoolBucket EnsurePool(GameObject prefab)
        {
            if (_pools.TryGetValue(prefab, out var bucket)) return bucket;

            var container = new GameObject(prefab.name).transform;
            container.SetParent(_root);

            bucket = new PoolBucket
            {
                Available = new Stack<GameObject>(),
                Container = container,
            };
            _pools[prefab] = bucket;
            return bucket;
        }

        private void NotifySpawn(GameObject instance)
        {
            instance.GetComponents(_poolableBuffer);
            for (var i = 0; i < _poolableBuffer.Count; i++)
                _poolableBuffer[i].OnSpawn();
        }

        private void NotifyDespawn(GameObject instance)
        {
            instance.GetComponents(_poolableBuffer);
            for (var i = 0; i < _poolableBuffer.Count; i++)
                _poolableBuffer[i].OnDespawn();
        }

        private struct PoolBucket
        {
            public Stack<GameObject> Available;
            public Transform         Container;
        }
    }
}
