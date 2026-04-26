using System;
using System.Collections.Generic;
using _Game.Scripts.Core.Enums;
using UnityEngine;

namespace _Game.Scripts.Core.Data
{
    [CreateAssetMenu(menuName = "Game/Unit Data", fileName = "UnitData")]
    public class UnitData : ScriptableObject
    {
        public GameObject unitPrefab;
        public float      moveSpeed = 6f;
        public List<UnitMaterialEntry> materials = new();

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
