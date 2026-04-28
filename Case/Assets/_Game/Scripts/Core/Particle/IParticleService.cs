using _Game.Scripts.Core.Enums;
using _Game.Scripts.Service;
using UnityEngine;

namespace _Game.Scripts.Core.Particle
{
    public interface IParticleService : IService
    {
        GameObject Play(ParticleId id, Transform parent, Color tint, bool worldPositionStays = false);
        void Play(ParticleId id, Vector3 position);
        void Stop(GameObject instance);
    }
}
