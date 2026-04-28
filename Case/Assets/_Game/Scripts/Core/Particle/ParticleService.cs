using System.Collections.Generic;
using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Enums;
using _Game.Scripts.Core.Pool;
using UnityEngine;

namespace _Game.Scripts.Core.Particle
{
    public class ParticleService : IParticleService
    {
        private readonly IPoolService _pool;
        private readonly Dictionary<ParticleId, GameObject> _prefabs = new();

        public ParticleService(ParticleData data, IPoolService pool)
        {
            _pool = pool;

            if (!data) return;

            foreach (var entry in data.entries)
            {
                if (!entry.prefab) continue;

                if (_prefabs.ContainsKey(entry.id))
                {
                    Debug.LogWarning($"[ParticleService] Duplicate ParticleId: {entry.id}");
                    continue;
                }

                _prefabs[entry.id] = entry.prefab;
                _pool.Prewarm(entry.prefab, entry.prewarmCount);
            }
        }

        public void Play(ParticleId id, Vector3 position)
            => Play(id, position, Quaternion.identity);

        public void Play(ParticleId id, Vector3 position, Quaternion rotation)
        {
            var go = Spawn(id);
            if (!go) return;

            PlaceAt(go, position, rotation);
        }
        
        public GameObject Play(ParticleId id, Transform parent, bool worldPositionStays = false)
        {
            var go = Spawn(id);
            if (!go) return null;

            AttachTo(go, parent, worldPositionStays);
            return go;
        }

        public GameObject Play(ParticleId id, Transform parent, Color tint, bool worldPositionStays = false)
        {
            var go = Spawn(id);
            if (!go) return null;

            AttachTo(go, parent, worldPositionStays);
            ApplyTint(go, tint);
            return go;
        }

        private static void PlaceAt(GameObject go, Vector3 position, Quaternion rotation)
        {
            var t = go.transform;
            t.SetParent(null, true);
            t.SetPositionAndRotation(position, rotation);
        }

        private static void ApplyTint(GameObject go, Color tint)
        {
            if (!go.TryGetComponent<ParticleSystem>(out var ps)) return;
            var main = ps.main;
            main.startColor = tint;
        }

        public void Stop(GameObject instance)
        {
            if (!instance) return;

            instance.transform.SetParent(null, true);

            if (instance.TryGetComponent<ParticleSystem>(out var ps))
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private static void AttachTo(GameObject go, Transform parent, bool worldPositionStays)
        {
            go.transform.SetParent(parent, worldPositionStays);

            if (!worldPositionStays)
            {
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
            }
        }

        private GameObject Spawn(ParticleId id)
        {
            if (!_prefabs.TryGetValue(id, out var prefab))
            {
                Debug.LogWarning($"[ParticleService] No prefab for: {id}");
                return null;
            }

            return _pool.Get(prefab);
        }
    }
}
