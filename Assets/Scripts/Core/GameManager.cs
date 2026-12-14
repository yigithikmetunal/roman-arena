using System;
using UnityEngine;

namespace RomanArena
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    /// <summary>
    /// Central coordinator for game states, scoring, combo multiplier, and persistent high scores.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private const string HighScoreKey = "RomanArena_HighScore";
        private const string BestWaveKey = "RomanArena_BestWave";

        public GameState State { get; private set; } = GameState.MainMenu;
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int BestWave { get; private set; }
        public int CurrentWave { get; private set; }
        public int EnemiesDefeated { get; private set; }
        public int ComboCount { get; private set; }
        public bool IsNewRecord { get; private set; }

        private float comboTimer;
        private const float ComboDuration = 3.5f;

        public event Action<GameState> OnStateChanged;
        public event Action<int, int, int> OnScoreChanged; // score, highScore, comboMultiplier
        public event Action<int, int> OnWaveStatusChanged; // waveNumber, enemiesRemaining
        public event Action<string, Color> OnAnnouncement;

        public PlayerController Player { get; private set; }
        public WaveManager WaveManager { get; private set; }
        public CameraController CameraController { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            BestWave = PlayerPrefs.GetInt(BestWaveKey, 0);
        }

        public void RegisterReferences(PlayerController player, WaveManager waveManager, CameraController cam)
        {
            Player = player;
            WaveManager = waveManager;
            CameraController = cam;
        }

        private void Update()
        {
            if (State == GameState.Playing)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    SetPaused(true);
                    return;
                }

                if (ComboCount > 0)
                {
                    comboTimer -= Time.deltaTime;
                    if (comboTimer <= 0f)
                    {
                        ComboCount = 0;
                        OnScoreChanged?.Invoke(Score, HighScore, GetComboMultiplier());
                    }
                }
            }
            else if (State == GameState.Paused)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    SetPaused(false);
                    return;
                }
            }

            if (Input.GetKeyDown(KeyCode.M))
            {
                AudioManager.Instance?.ToggleMute();
            }
        }

        public int GetComboMultiplier()
        {
            if (ComboCount >= 10) return 4;
            if (ComboCount >= 6) return 3;
            if (ComboCount >= 3) return 2;
            return 1;
        }

        public void StartNewGame()
        {
            Time.timeScale = 1f;
            Score = 0;
            CurrentWave = 0;
            EnemiesDefeated = 0;
            ComboCount = 0;
            comboTimer = 0f;
            IsNewRecord = false;

            ClearArenaEntities();

            if (Player != null)
            {
                Player.ResetPlayer();
            }

            SetState(GameState.Playing);
            OnScoreChanged?.Invoke(Score, HighScore, 1);

            if (WaveManager != null)
            {
                WaveManager.StartWaves();
            }
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            ClearArenaEntities();

            if (WaveManager != null)
            {
                WaveManager.StopWaves();
            }

            if (Player != null)
            {
                Player.ResetPlayer();
            }

            SetState(GameState.MainMenu);
        }

        public void SetPaused(bool paused)
        {
            if (State != GameState.Playing && State != GameState.Paused)
                return;

            Time.timeScale = paused ? 0f : 1f;
            SetState(paused ? GameState.Paused : GameState.Playing);
            AudioManager.Instance?.PlayUIClick();
        }

        public void TriggerGameOver()
        {
            if (State == GameState.GameOver) return;

            if (WaveManager != null)
            {
                WaveManager.StopWaves();
            }

            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewRecord = true;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
            }

            if (CurrentWave > BestWave)
            {
                BestWave = CurrentWave;
                PlayerPrefs.SetInt(BestWaveKey, BestWave);
            }

            PlayerPrefs.Save();
            AudioManager.Instance?.PlayGameOver();
            SetState(GameState.GameOver);
        }

        public void RegisterEnemyKill(int basePoints, Vector3 worldPos)
        {
            EnemiesDefeated++;
            ComboCount++;
            comboTimer = ComboDuration;

            int mult = GetComboMultiplier();
            int gained = basePoints * mult;
            Score += gained;

            if (Score > HighScore)
            {
                HighScore = Score;
                IsNewRecord = true;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
            }

            string label = mult > 1 ? $"+{gained} (x{mult})" : $"+{gained}";
            CombatEffects.SpawnFloatingText(worldPos + Vector3.up * 0.6f, label, new Color(1f, 0.86f, 0.35f), 0.9f);
            OnScoreChanged?.Invoke(Score, HighScore, mult);
        }

        public void ResetCombo()
        {
            if (ComboCount == 0) return;
            ComboCount = 0;
            comboTimer = 0f;
            OnScoreChanged?.Invoke(Score, HighScore, 1);
        }

        public void NotifyWaveStatus(int wave, int remaining)
        {
            CurrentWave = wave;
            if (CurrentWave > BestWave)
            {
                BestWave = CurrentWave;
                PlayerPrefs.SetInt(BestWaveKey, BestWave);
            }

            OnWaveStatusChanged?.Invoke(wave, remaining);
        }

        public void ShowAnnouncement(string message, Color color)
        {
            OnAnnouncement?.Invoke(message, color);
        }

        public void QuitGame()
        {
            AudioManager.Instance?.PlayUIClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void SetState(GameState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(State);
        }

        private void ClearArenaEntities()
        {
            foreach (var enemy in FindObjectsByType<EnemyController>())
            {
                Destroy(enemy.gameObject);
            }

            foreach (var arrow in FindObjectsByType<ArrowProjectile>())
            {
                Destroy(arrow.gameObject);
            }

            foreach (var pickup in FindObjectsByType<HealthPickup>())
            {
                Destroy(pickup.gameObject);
            }
        }
    }
}
