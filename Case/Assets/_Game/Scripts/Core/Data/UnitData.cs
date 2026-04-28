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
        public Material outlineMaterial;
        
        [Header("Movement Settings")]
        public float  moveSpeed = 6f;
        public float gridOffsetAmount   = 1.5f;
        public float slotOffsetAmount  = 1f;
        
        [Header("Shift Animation Settings")]
        public float shiftJumpPower = 0.5f;
        public int   shiftNumJumps  = 1;
        public float shiftDuration  = 0.2f;
        
        [Header("Match Polish Settings")]
        public float matchRiseAmount = 1.5f;    
        public float matchRiseDuration = 0.25f;  
        public float matchMergeDuration = 0.15f;

        public Material GetMaterial(UnitColor color)
        {
            for (var i = 0; i < materials.Count; i++)
            {
                if (materials[i].color == color)
                    return materials[i].material;
            }
            return null;
        }

        public Color GetTintColor(UnitColor color)
        {
            var mat = GetMaterial(color);
            return mat ? mat.color : Color.white;
        }
    }

    [Serializable]
    public class UnitMaterialEntry
    {
        public UnitColor color;
        public Material  material;
    }
}
