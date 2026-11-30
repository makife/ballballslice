using System.Collections;
using BallBallSlice.Equipment;
using BallBallSlice.Modes.Boss;
using BallBallSlice.Modes.BouncingBalls;
using BallBallSlice.Modes.FallingBlocks;
using BallBallSlice.Modes.Snake;
using BallBallSlice.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BallBallSlice.Core
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private const string LevelPrefKey = "ballballslice.level";

        [SerializeField] private BouncingBallsSpawner ballsSpawner;
        [SerializeField] private FallingBlocksSpawner blocksSpawner;
        [SerializeField] private SnakeSpawner snakeSpawner;
        [SerializeField] private BossSpawner bossSpawner;
        [SerializeField] private LevelEndPanel levelEndPanel;

        private GameplayMode _activeMode;

        public int CurrentLevel { get; private set; }
        public GameState State { get; private set; } = GameState.Playing;

        private void Awake()
        {
            Instance = this;
            CurrentLevel = Mathf.Max(1, PlayerPrefs.GetInt(LevelPrefKey, 1));
        }

        private void Start()
        {
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.Died += TriggerGameOver;
            }

            StartLevel();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.Died -= TriggerGameOver;
            }
        }

        private void StartLevel()
        {
            State = GameState.Playing;
            BallTarget.ActiveCount = 0;

            // Her 10. seviye boss, her 5. seviye (10'un kati olmayan) mini-boss (PROMPT S2.4).
            // Bu, normal mod rotasyonunu (ModeSelector) o seviye icin gecersiz kilar.
            var isBossLevel = CurrentLevel % 10 == 0;
            var isMiniBossLevel = !isBossLevel && CurrentLevel % 5 == 0;
            _activeMode = isBossLevel || isMiniBossLevel ? GameplayMode.Boss : ModeSelector.GetModeForLevel(CurrentLevel);

            if (ballsSpawner != null)
            {
                ballsSpawner.gameObject.SetActive(_activeMode == GameplayMode.BouncingBalls);
            }

            if (blocksSpawner != null)
            {
                blocksSpawner.gameObject.SetActive(_activeMode == GameplayMode.FallingBlocks);
            }

            if (snakeSpawner != null)
            {
                snakeSpawner.gameObject.SetActive(_activeMode == GameplayMode.Snake);
            }

            if (bossSpawner != null)
            {
                bossSpawner.gameObject.SetActive(_activeMode == GameplayMode.Boss);
            }

            switch (_activeMode)
            {
                case GameplayMode.BouncingBalls:
                    ballsSpawner?.SpawnLevel(CurrentLevel);
                    break;
                case GameplayMode.FallingBlocks:
                    blocksSpawner?.SpawnLevel(CurrentLevel);
                    break;
                case GameplayMode.Snake:
                    snakeSpawner?.SpawnLevel(CurrentLevel);
                    break;
                case GameplayMode.Boss:
                    bossSpawner?.SpawnLevel(CurrentLevel);
                    break;
            }

            StartCoroutine(WatchForLevelComplete());
        }

        private bool IsModeComplete()
        {
            switch (_activeMode)
            {
                case GameplayMode.BouncingBalls:
                    return BallTarget.ActiveCount <= 0;
                case GameplayMode.FallingBlocks:
                    return blocksSpawner != null && blocksSpawner.IsLevelComplete;
                case GameplayMode.Snake:
                    return snakeSpawner != null && snakeSpawner.IsLevelComplete;
                case GameplayMode.Boss:
                    return bossSpawner != null && bossSpawner.IsLevelComplete;
                default:
                    return false;
            }
        }

        private IEnumerator WatchForLevelComplete()
        {
            // Oyuncunun en az bir hedef gorup nisan almasina firsat vermek icin kisa bekleme.
            yield return new WaitForSeconds(0.5f);

            while (State == GameState.Playing && !IsModeComplete())
            {
                yield return null;
            }

            if (State == GameState.Playing)
            {
                CompleteLevel();
            }
        }

        private void CompleteLevel()
        {
            State = GameState.LevelComplete;
            PlayerInventory.GrantFragmentsForLevelCompletion(CurrentLevel);
            CurrentLevel++;
            PlayerPrefs.SetInt(LevelPrefKey, CurrentLevel);

            if (levelEndPanel != null)
            {
                levelEndPanel.ShowWin();
            }
        }

        public void TriggerGameOver()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            State = GameState.GameOver;

            if (levelEndPanel != null)
            {
                levelEndPanel.ShowLose();
            }
        }

        public void RetryLevel()
        {
            SceneManager.LoadScene("Game");
        }

        public void ProceedToNextLevel()
        {
            SceneManager.LoadScene("Game");
        }
    }
}
