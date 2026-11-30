using BallBallSlice.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BallBallSlice.UI
{
    // Game sahnesi disinda (orn. Karakter ekrani) guncel coin bakiyesini gostermek icin kucuk,
    // tekrar kullanilabilir bir bilesen (HudController Game sahnesine ozel alanlar tasiyor).
    public class CoinsDisplay : MonoBehaviour
    {
        [SerializeField] private Text coinsText;

        private void OnEnable()
        {
            if (CoinWallet.Instance != null)
            {
                CoinWallet.Instance.CoinsChanged += Refresh;
                Refresh(CoinWallet.Instance.Coins);
            }
        }

        private void OnDisable()
        {
            if (CoinWallet.Instance != null)
            {
                CoinWallet.Instance.CoinsChanged -= Refresh;
            }
        }

        private void Refresh(int coins)
        {
            if (coinsText != null)
            {
                coinsText.text = "Coin: " + coins;
            }
        }
    }
}
