using System;
using BallBallSlice.Equipment;
using UnityEngine;

namespace BallBallSlice.Core
{
    // Basit PlayerPrefs ile saklama; M6'da versiyonlu JSON save sistemine tasinacak (bkz. PROMPT S8).
    public class CoinWallet : MonoBehaviour
    {
        public static CoinWallet Instance { get; private set; }

        public event Action<int> CoinsChanged;

        private const string PrefKey = "ballballslice.coins";

        private int _coins;
        public int Coins => _coins;

        private void Awake()
        {
            Instance = this;
            _coins = PlayerPrefs.GetInt(PrefKey, 0);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            var bonus = PlayerStats.CoinBonusMultiplier;
            amount = Mathf.RoundToInt(amount * bonus);

            _coins += amount;
            PlayerPrefs.SetInt(PrefKey, _coins);
            CoinsChanged?.Invoke(_coins);
        }

        // Kuşanma ekranı ve item yükseltmeleri coin harcıyor (bkz. PROMPT S5).
        public bool TrySpend(int amount)
        {
            if (amount <= 0 || _coins < amount)
            {
                return false;
            }

            _coins -= amount;
            PlayerPrefs.SetInt(PrefKey, _coins);
            CoinsChanged?.Invoke(_coins);
            return true;
        }
    }
}
