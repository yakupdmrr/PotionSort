using UnityEngine;

namespace PotionSort.Core
{
    public enum GameState
    {
        Loading,
        MainMenu,
        Playing,
        Paused,
        Win
    }

    /// <summary>
    /// State Machine pattern - Oyun durumlarını yönetir.
    /// </summary>
    public class GameStateManager : MonoBehaviour
    {
        public GameState CurrentState { get; private set; } = GameState.Loading;

        public void SetState(GameState newState)
        {
            if (CurrentState == newState) return;

            Debug.Log($"[GameState] {CurrentState} -> {newState}");
            CurrentState = newState;
            EventBus.TriggerGameStateChanged(newState);
        }

        public void Pause()
        {
            if (CurrentState != GameState.Playing) return;
            SetState(GameState.Paused);
            Time.timeScale = 0f;
            EventBus.TriggerGamePaused();
        }

        public void Resume()
        {
            if (CurrentState != GameState.Paused) return;
            SetState(GameState.Playing);
            Time.timeScale = 1f;
            EventBus.TriggerGameResumed();
        }
    }
}
