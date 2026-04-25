using UnityEngine;

namespace _Game.Scripts.Core.Grid
{
    [CreateAssetMenu(menuName = "Game/Tile Data", fileName = "TileData")]
    public class TileData : ScriptableObject
    {
        public GameObject tilePrefab;
        public float cellSize = 1f;
    }
}
