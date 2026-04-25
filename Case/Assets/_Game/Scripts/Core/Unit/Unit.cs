using _Game.Scripts.Core.Enums;
using _Game.Scripts.Core.Pool;
using UnityEngine;

namespace _Game.Scripts.Core.Unit
{
    public class Unit : MonoBehaviour, IPoolable
    {
        [SerializeField] private new SkinnedMeshRenderer renderer;

        public int       x;
        public int       y;
        public UnitColor color;

        public void Initialize(UnitColor unitColor, int cellX, int cellY, Material material)
        {
            color = unitColor;
            x     = cellX;
            y     = cellY;
            
            renderer.sharedMaterial = material;
            gameObject.name = $"Unit_{cellX}_{cellY}_{unitColor}";
        }

        public void OnSpawn()   { }
        public void OnDespawn() { }
    }
}
