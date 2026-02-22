using PotionSort.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PotionSort.UI
{
    /// <summary>
    /// Kazanma ekranı UI. Tebrikler mesajı ve sonraki seviye butonu.
    /// </summary>
    public class WinScreenUI : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI congratsText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button menuButton;

        private void Start()
        {
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(OnNextLevelClicked);

            if (menuButton != null)
                menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void OnEnable()
        {
            EventBus.OnLevelWon += ShowCongrats;
        }

        private void OnDisable()
        {
            EventBus.OnLevelWon -= ShowCongrats;
        }

        private void ShowCongrats()
        {
            if (congratsText != null)
            {
                int level = GameManager.Instance.CurrentLevelIndex + 1;
                congratsText.text = $"Tebrikler!\nSeviye {level} Tamamlandı!";
            }
        }

        private void OnNextLevelClicked()
        {
            GameManager.Instance.NextLevel();
        }

        private void OnMenuClicked()
        {
            GameManager.Instance.LoadMainMenu();
        }
    }
}
