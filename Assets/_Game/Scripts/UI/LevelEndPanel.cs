using BallBallSlice.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BallBallSlice.UI
{
    // M2 icin islevsel ama sade bir ekran; polish (animasyon, "2x Al" reklam akisi vb.)
    // M7/M8'de monetizasyon ve gorsel cila fazlarinda eklenecek.
    public class LevelEndPanel : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Button actionButton;
        [SerializeField] private Text actionButtonText;

        private void Awake()
        {
            if (root != null)
            {
                root.SetActive(false);
            }

            if (actionButton != null)
            {
                actionButton.onClick.AddListener(OnActionClicked);
            }
        }

        public void ShowWin()
        {
            Show("Seviye tamamlandi!", "Devam");
        }

        public void ShowLose()
        {
            Show("Kaybettin", "Yeniden dene");
        }

        private void Show(string title, string actionLabel)
        {
            if (root != null)
            {
                root.SetActive(true);
            }

            if (titleText != null)
            {
                titleText.text = title;
            }

            if (coinsText != null)
            {
                coinsText.text = "Coin: " + (CoinWallet.Instance != null ? CoinWallet.Instance.Coins : 0);
            }

            if (actionButtonText != null)
            {
                actionButtonText.text = actionLabel;
            }
        }

        private void OnActionClicked()
        {
            if (LevelManager.Instance == null)
            {
                return;
            }

            if (LevelManager.Instance.State == GameState.GameOver)
            {
                LevelManager.Instance.RetryLevel();
            }
            else
            {
                LevelManager.Instance.ProceedToNextLevel();
            }
        }
    }
}
