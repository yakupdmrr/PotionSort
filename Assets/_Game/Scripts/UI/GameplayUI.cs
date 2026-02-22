using PotionSort.Core;
using PotionSort.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace PotionSort.UI
{
    /// <summary>
    /// Oyun içi UI. Seviye numarası, Undo ve Restart butonları.
    /// </summary>
    public class GameplayUI : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI levelText;
        [SerializeField] private Button undoButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;

        private LevelController levelController;

        private void Start()
        {
            levelController = FindFirstObjectByType<LevelController>();

            if (undoButton != null)
                undoButton.onClick.AddListener(OnUndoClicked);

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (menuButton != null)
                menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void OnEnable()
        {
            EventBus.OnLevelLoaded += UpdateLevelText;
        }

        private void OnDisable()
        {
            EventBus.OnLevelLoaded -= UpdateLevelText;
        }

        private void UpdateLevelText(int levelIndex)
        {
            if (levelText != null)
                levelText.text = $"Seviye {levelIndex + 1}";
        }

        private void OnUndoClicked()
        {
            if (levelController != null)
            {
                var pourController = levelController.GetPourController();
                if (pourController != null)
                    pourController.Undo();
            }
        }

        private void OnRestartClicked()
        {
            GameManager.Instance.RestartLevel();
        }

        private void OnMenuClicked()
        {
            GameManager.Instance.LoadMainMenu();
        }
    }
}
