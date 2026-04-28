using _Game.Scripts.Events;
using TMPro;
using UnityEngine;

namespace _Game.Scripts.Core.UI
{
    public class UIController : MonoBehaviour, IUIController
    {
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;
        [SerializeField] private TMP_Text   levelInfoText;

        private void OnEnable()
        {
            EventBus.Subscribe<GameWonEvent>(OnGameWon);
            EventBus.Subscribe<GameLostEvent>(OnGameLost);
            EventBus.Subscribe<LevelStartedEvent>(OnLevelStarted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameWonEvent>(OnGameWon);
            EventBus.Unsubscribe<GameLostEvent>(OnGameLost);
            EventBus.Unsubscribe<LevelStartedEvent>(OnLevelStarted);
        }

        public void ShowWinPanel()
        {
            winPanel.SetActive(true);
        }

        public void ShowLosePanel()
        {
            losePanel.SetActive(true);
        }

        public void HideAllPanels()
        {
            winPanel.SetActive(false);
            losePanel.SetActive(false);
        }

        public void OnNextLevelClicked()
        {
            HideAllPanels();
            EventBus.Publish(new NextLevelRequestedEvent());
        }

        public void OnRetryClicked()
        {
            HideAllPanels();
            EventBus.Publish(new RestartLevelRequestedEvent());
        }

        private void OnGameWon(GameWonEvent e) => ShowWinPanel();
        private void OnGameLost(GameLostEvent e) => ShowLosePanel();
        private void OnLevelStarted(LevelStartedEvent e) => levelInfoText.text = $"Level {e.levelIndex + 1}";
    }
}
