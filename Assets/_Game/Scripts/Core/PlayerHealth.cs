using System;
using BallBallSlice.Equipment;
using BallBallSlice.Gameplay;
using BallBallSlice.Modes.Boss;
using BallBallSlice.Modes.BouncingBalls;
using UnityEngine;

namespace BallBallSlice.Core
{
    public class PlayerHealth : MonoBehaviour
    {
        public static PlayerHealth Instance { get; private set; }

        public event Action<int> LivesChanged;
        public event Action Died;

        [SerializeField] private int startingLives = 1;
        [SerializeField] private float invincibilityDuration = 1f;

        private int _lives;
        private float _invincibleUntil;

        public int Lives => _lives;

        private void Awake()
        {
            Instance = this;

            var cfg = BallBallSlice.Data.BalanceConfig.Data.player;
            startingLives = cfg.startingLives > 0 ? cfg.startingLives : startingLives;
            invincibilityDuration = cfg.invincibilityDuration;
            _lives = startingLives + PlayerStats.BonusLives;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<BallTarget>() != null || other.GetComponent<BossTarget>() != null)
            {
                TakeHit();
            }
        }

        public void TakeHit()
        {
            if (Time.time < _invincibleUntil)
            {
                return;
            }

            if (PlayerPowerUps.Instance != null && PlayerPowerUps.Instance.ShieldActive)
            {
                return;
            }

            _lives = Mathf.Max(0, _lives - 1);
            _invincibleUntil = Time.time + invincibilityDuration;
            LivesChanged?.Invoke(_lives);

            if (_lives <= 0)
            {
                Died?.Invoke();
            }
        }
    }
}
