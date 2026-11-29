using BallBallSlice.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BallBallSlice.UI
{
    public class HudController : MonoBehaviour
    {
        [SerializeField] private Text levelText;
        [SerializeField] private Text livesText;
        [SerializeField] private Text coinsText;

        private void Start()
        {
            if (LevelManager.Instance != null && levelText != null)
            {
                levelText.text = "Seviye " + LevelManager.Instance.CurrentLevel;
            }

            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.LivesChanged += OnLivesChanged;
                OnLivesChanged(PlayerHealth.Instance.Lives);
            }

            if (CoinWallet.Instance != null)
            {
                CoinWallet.Instance.CoinsChanged += OnCoinsChanged;
                OnCoinsChanged(CoinWallet.Instance.Coins);
            }
        }

        private void OnDestroy()
        {
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.LivesChanged -= OnLivesChanged;
            }

            if (CoinWallet.Instance != null)
            {
                CoinWallet.Instance.CoinsChanged -= OnCoinsChanged;
            }
        }

        private void OnLivesChanged(int lives)
        {
            if (livesText != null)
            {
                livesText.text = "Can: " + lives;
            }
        }

        private void OnCoinsChanged(int coins)
        {
            if (coinsText != null)
            {
                coinsText.text = "Coin: " + coins;
            }
        }
    }
}
