using System.Collections;
using BallBallSlice.Modes.BouncingBalls;
using BallBallSlice.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BallBallSlice.Core
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private const string LevelPrefKey = "ballballslice.level";

        [SerializeField] private BouncingBallsSpawner spawner;
        [SerializeField] private LevelEndPanel levelEndPanel;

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
                PlayerHealth.Instance.Died += OnPlayerDied;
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
                PlayerHealth.Instance.Died -= OnPlayerDied;
            }
        }

        private void StartLevel()
        {
            State = GameState.Playing;
            BallTarget.ActiveCount = 0;

            if (spawner != null)
            {
                spawner.SpawnLevel(CurrentLevel);
            }

            StartCoroutine(WatchForLevelComplete());
        }

        private IEnumerator WatchForLevelComplete()
        {
            // Oyuncunun en az bir top gorup nisan almasina firsat vermek icin kisa bekleme.
            yield return new WaitForSeconds(0.5f);

            while (State == GameState.Playing && BallTarget.ActiveCount > 0)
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
            CurrentLevel++;
            PlayerPrefs.SetInt(LevelPrefKey, CurrentLevel);

            if (levelEndPanel != null)
            {
                levelEndPanel.ShowWin();
            }
        }

        private void OnPlayerDied()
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
