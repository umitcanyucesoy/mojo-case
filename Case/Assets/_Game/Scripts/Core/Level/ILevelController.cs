namespace _Game.Scripts.Core.Level
{
    public interface ILevelController
    {
        public int CurrentLevelIndex { get; }

        public void StartLevel();
        public void StartLevel(int index);
    }
}
