using PotionSort.Core;
using UnityEngine;

namespace PotionSort.UI
{
    /// <summary>
    /// UI panel yönetimi. Panel geçişlerini ve görünürlüğünü kontrol eder.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject gameplayPanel;
        [SerializeField] private GameObject winScreenPanel;

        private void Awake()
        {
            ServiceLocator.Register(this);
        }

        private void OnEnable()
        {
            EventBus.OnGameStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            EventBus.OnGameStateChanged -= HandleStateChanged;
            ServiceLocator.Unregister<UIManager>();
        }

        private void HandleStateChanged(GameState state)
        {
            HideAll();

            switch (state)
            {
                case GameState.MainMenu:
                    ShowPanel(mainMenuPanel);
                    break;
                case GameState.Playing:
                    ShowPanel(gameplayPanel);
                    break;
                case GameState.Win:
                    ShowPanel(winScreenPanel);
                    break;
            }
        }

        public void ShowPanel(GameObject panel)
        {
            if (panel != null) panel.SetActive(true);
        }

        public void HidePanel(GameObject panel)
        {
            if (panel != null) panel.SetActive(false);
        }

        private void HideAll()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (gameplayPanel != null) gameplayPanel.SetActive(false);
            if (winScreenPanel != null) winScreenPanel.SetActive(false);
        }
    }
}
