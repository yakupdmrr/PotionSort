using PotionSort.Core;
using PotionSort.Data;
using UnityEngine;
using UnityEngine.UI;

namespace PotionSort.UI
{
    /// <summary>
    /// Ana menü UI kontrolü. Oyun başlatma ve seviye seçimi.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button[] levelButtons;
        [SerializeField] private TMPro.TextMeshProUGUI titleText;

        private void Start()
        {
            if (playButton != null)
                playButton.onClick.AddListener(OnPlayClicked);

            SetupLevelButtons();
        }

        private void OnPlayClicked()
        {
            // Kaldığı seviyeden devam et
            var progress = PlayerProgressData.Load();
            int level = Mathf.Clamp(progress.currentLevel, 0, 4);
            GameManager.Instance.StartLevel(level);
        }

        private void SetupLevelButtons()
        {
            if (levelButtons == null) return;

            var progress = PlayerProgressData.Load();

            for (int i = 0; i < levelButtons.Length; i++)
            {
                int levelIndex = i; // Closure için kopyala
                Button btn = levelButtons[i];
                if (btn == null) continue;

                btn.onClick.AddListener(() => GameManager.Instance.StartLevel(levelIndex));

                // Kilitli seviyeleri deaktif et
                btn.interactable = (i <= progress.currentLevel);
            }
        }
    }
}
