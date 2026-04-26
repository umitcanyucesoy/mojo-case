using System;
using System.Collections.Generic;
using _Game.Scripts.Core.Enums;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Unit Data", fileName = "UnitData")]
    public class UnitData : ScriptableObject
    {
        [Header("Unit Settings")]
        public GameObject unitPrefab;
        public List<UnitMaterialEntry> materials = new();
        
        [Header("Movement Settings")]
        public float  moveSpeed = 6f;
        public float gridOffsetAmount   = 1.5f;
        public float slotOffsetAmount  = 1f;

        public Material GetMaterial(UnitColor color)
        {
            for (var i = 0; i < materials.Count; i++)
            {
                if (materials[i].color == color)
                    return materials[i].material;
            }
            return null;
        }
    }

    [Serializable]
    public class UnitMaterialEntry
    {
        public UnitColor color;
        public Material  material;
    }
}
