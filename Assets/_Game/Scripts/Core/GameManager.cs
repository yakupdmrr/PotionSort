using UnityEngine;
using UnityEngine.SceneManagement;

namespace PotionSort.Core
{
    /// <summary>
    /// Singleton pattern - Oyunun ana yönetici sınıfı.
    /// Bootstrap sahnesinde oluşturulur, DontDestroyOnLoad ile kalıcıdır.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private int startLevelIndex = 0;

        private GameStateManager stateManager;

        public GameStateManager StateManager => stateManager;
        public int CurrentLevelIndex { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            stateManager = gameObject.AddComponent<GameStateManager>();
            ServiceLocator.Register(this);
            ServiceLocator.Register(stateManager);
        }

        private void Start()
        {
            CurrentLevelIndex = Data.PlayerProgressData.Load().currentLevel;
            LoadMainMenu();
        }

        public void LoadMainMenu()
        {
            stateManager.SetState(GameState.Loading);
            SceneManager.LoadScene("MainMenu");
            stateManager.SetState(GameState.MainMenu);
        }

        public void StartLevel(int levelIndex)
        {
            CurrentLevelIndex = levelIndex;
            stateManager.SetState(GameState.Loading);
            SceneManager.LoadScene("Gameplay");
            stateManager.SetState(GameState.Playing);
            EventBus.TriggerLevelLoaded(levelIndex);
        }

        public void RestartLevel()
        {
            StartLevel(CurrentLevelIndex);
            EventBus.TriggerLevelRestarted();
        }

        public void NextLevel()
        {
            int next = CurrentLevelIndex + 1;
            if (next >= 5) // 5 seviye var
            {
                LoadMainMenu();
                return;
            }
            StartLevel(next);
        }

        public void OnLevelComplete()
        {
            stateManager.SetState(GameState.Win);

            // İlerlemeyi kaydet
            var progress = Data.PlayerProgressData.Load();
            if (CurrentLevelIndex >= progress.currentLevel)
            {
                progress.currentLevel = CurrentLevelIndex + 1;
                progress.Save();
            }

            EventBus.TriggerLevelWon();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                ServiceLocator.Clear();
                EventBus.Clear();
                Instance = null;
            }
        }
    }
}
