using _Game.Scripts.Core.Data;

namespace _Game.Scripts.Core.Unit
{
    public interface IUnitController
    {
        public void SpawnUnits(LevelData levelData);
        public void DespawnAll();
    }
}
