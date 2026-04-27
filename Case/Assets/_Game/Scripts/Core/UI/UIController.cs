using _Game.Scripts.Events;
using _Game.Scripts.UI;
using UnityEngine;

namespace _Game.Scripts.Core.UI
{
    public class UIController : MonoBehaviour, IUIController
    {
        [SerializeField] private GameObject winPanel;

        private void OnEnable() => EventBus.Subscribe<GameWonEvent>(OnGameWon);
        private void OnDisable() => EventBus.Unsubscribe<GameWonEvent>(OnGameWon);

        private void Awake() => HideAllPanels();

        public void ShowWinPanel()
        {
            if (winPanel) winPanel.SetActive(true);
        }

        public void HideAllPanels()
        {
            if (winPanel) winPanel.SetActive(false);
        }

        private void OnGameWon(GameWonEvent e) => ShowWinPanel();
    }
}
