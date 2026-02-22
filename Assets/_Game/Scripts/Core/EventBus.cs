using System;
using UnityEngine;

namespace PotionSort.Core
{
    /// <summary>
    /// Observer pattern - Global event sistemi.
    /// Tüm oyun bileşenleri bu sınıf üzerinden haberleşir (loose coupling).
    /// </summary>
    public static class EventBus
    {
        // Game State
        public static event Action<GameState> OnGameStateChanged;
        public static event Action OnGamePaused;
        public static event Action OnGameResumed;

        // Level
        public static event Action<int> OnLevelLoaded;
        public static event Action OnLevelWon;
        public static event Action OnLevelRestarted;

        // Gameplay
        public static event Action<Gameplay.Vial> OnVialSelected;
        public static event Action OnPourStarted;
        public static event Action OnPourComplete;
        public static event Action OnMoveUndone;

        // UI
        public static event Action<int> OnScoreChanged;

        // Game State Events
        public static void TriggerGameStateChanged(GameState newState)
        {
            OnGameStateChanged?.Invoke(newState);
        }

        public static void TriggerGamePaused() => OnGamePaused?.Invoke();
        public static void TriggerGameResumed() => OnGameResumed?.Invoke();

        // Level Events
        public static void TriggerLevelLoaded(int levelIndex)
        {
            OnLevelLoaded?.Invoke(levelIndex);
        }

        public static void TriggerLevelWon() => OnLevelWon?.Invoke();
        public static void TriggerLevelRestarted() => OnLevelRestarted?.Invoke();

        // Gameplay Events
        public static void TriggerVialSelected(Gameplay.Vial vial)
        {
            OnVialSelected?.Invoke(vial);
        }

        public static void TriggerPourStarted() => OnPourStarted?.Invoke();
        public static void TriggerPourComplete() => OnPourComplete?.Invoke();
        public static void TriggerMoveUndone() => OnMoveUndone?.Invoke();

        // UI Events
        public static void TriggerScoreChanged(int newScore)
        {
            OnScoreChanged?.Invoke(newScore);
        }

        public static void Clear()
        {
            OnGameStateChanged = null;
            OnGamePaused = null;
            OnGameResumed = null;
            OnLevelLoaded = null;
            OnLevelWon = null;
            OnLevelRestarted = null;
            OnVialSelected = null;
            OnPourStarted = null;
            OnPourComplete = null;
            OnMoveUndone = null;
            OnScoreChanged = null;
        }
    }
}
