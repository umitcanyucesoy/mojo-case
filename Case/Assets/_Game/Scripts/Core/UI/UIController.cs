using _Game.Scripts.Events;
using UnityEngine;

namespace _Game.Scripts.Core.UI
{
    public class UIController : MonoBehaviour, IUIController
    {
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;

        private void OnEnable()
        {
            EventBus.Subscribe<GameWonEvent>(OnGameWon);
            EventBus.Subscribe<GameLostEvent>(OnGameLost);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameWonEvent>(OnGameWon);
            EventBus.Unsubscribe<GameLostEvent>(OnGameLost);
        }

        private void Awake() => HideAllPanels();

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

        private void OnGameWon(GameWonEvent e) => ShowWinPanel();
        private void OnGameLost(GameLostEvent e) => ShowLosePanel();
    }
}
