using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Pool Data", fileName = "PoolData")]
    public class PoolData : ScriptableObject
    {
        public List<PoolEntry> entries = new();
    }

    [Serializable]
    public class PoolEntry
    {
        public string label;
        public GameObject prefab;
        public int prewarmCount;
    }
}
