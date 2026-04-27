using _Game.Scripts.Core.Data;
using _Game.Scripts.Core.Slot;
using LevelData = _Game.Scripts.Core.Data.LevelData;

namespace _Game.Scripts.Core.Unit
{
    public interface IUnitController
    {
        public void Initialize(ISlotController slotController);
        public void SpawnUnits(LevelData levelData);
        public void DespawnAll();
    }
}
