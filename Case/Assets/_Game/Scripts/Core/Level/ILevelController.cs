using _Game.Scripts.Core.Unit;

namespace _Game.Scripts.Core.Level
{
    public interface ILevelController
    {
        public int CurrentLevelIndex { get; }
        public int LevelCount { get; }

        public void Initialize(IUnitController unitController);
        public void StartLevel();
        public void StartLevel(int index);
        public void NextLevel();
        public void RestartLevel();
    }
}
