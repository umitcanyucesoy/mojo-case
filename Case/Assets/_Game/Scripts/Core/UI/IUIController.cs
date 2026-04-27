namespace _Game.Scripts.Core.UI
{
    public interface IUIController
    {
        public void ShowWinPanel();
        public void ShowLosePanel();
        public void HideAllPanels();
        public void OnNextLevelClicked();
        public void OnRetryClicked();
    }
}
