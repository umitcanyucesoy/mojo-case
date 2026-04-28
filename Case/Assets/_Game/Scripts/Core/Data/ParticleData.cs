using System;
using System.Collections.Generic;
using _Game.Scripts.Core.Enums;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Particle Data", fileName = "ParticleData")]
    public class ParticleData : ScriptableObject
    {
        public List<ParticleEntry> entries = new();
    }

    [Serializable]
    public class ParticleEntry
    {
        public ParticleId id;
        public GameObject prefab;
        public int prewarmCount;
    }
}
