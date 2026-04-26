using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Level;
using _Game.Scripts.Service;

namespace _Game.Scripts.Core.Grid
{
    public interface IGridService : IService
    {
        public int Width  { get; }
        public int Height { get; }

        public Tile GetTile(int x, int y);
        public bool HasFreeNeighbor(int x, int y);
        public void BuildGrid(LevelData levelData);
    }
}
