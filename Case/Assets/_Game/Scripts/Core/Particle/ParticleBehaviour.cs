using _Game.Scripts.Core.Pool;
using _Game.Scripts.Service;
using UnityEngine;

namespace _Game.Scripts.Core.Particle
{
    [RequireComponent(typeof(ParticleSystem))]
    public class ParticleBehaviour : MonoBehaviour, IPoolable
    {
        public ParticleSystem ps;
        private IPoolService _pool;

        private void Awake()
        {
            var main = ps.main;
            main.stopAction = ParticleSystemStopAction.Callback;
        }

        public void OnSpawn()
        {
            _pool ??= ServiceLocator.Get<IPoolService>();
            ps.Clear(true);
            ps.Play(true);
        }

        public void OnDespawn()
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void OnParticleSystemStopped()
        {
            _pool.Release(gameObject);
        }
    }
}
