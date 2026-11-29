using BallBallSlice.Data;
using BallBallSlice.Modes.BouncingBalls;
using UnityEngine;

namespace BallBallSlice.Gameplay
{
    // 6 power-up turunun hepsi burada: Cift Atis/Hizli Atis/Mikanatis sadece bir sure acik bir
    // bayrak; Delici Mermi Bullet'in kendi kontrolunde; Kalkan PlayerHealth'in kontrolunde;
    // Bomba ise pickup alinir alinmaz aninda tetiklenen (sureli olmayan) bir efekt.
    public class PlayerPowerUps : MonoBehaviour
    {
        public static PlayerPowerUps Instance { get; private set; }

        private float _doubleShotUntil;
        private float _fastShotUntil;
        private float _piercingUntil;
        private float _shieldUntil;
        private float _magnetUntil;

        public bool DoubleShotActive => Time.time < _doubleShotUntil;
        public bool FastShotActive => Time.time < _fastShotUntil;
        public bool PiercingActive => Time.time < _piercingUntil;
        public bool ShieldActive => Time.time < _shieldUntil;
        public bool MagnetActive => Time.time < _magnetUntil;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Activate(PowerUpType type)
        {
            var duration = BalanceConfig.Data.powerUps.durationSeconds;

            switch (type)
            {
                case PowerUpType.DoubleShot:
                    _doubleShotUntil = Time.time + duration;
                    break;
                case PowerUpType.FastShot:
                    _fastShotUntil = Time.time + duration;
                    break;
                case PowerUpType.PiercingBullet:
                    _piercingUntil = Time.time + duration;
                    break;
                case PowerUpType.Shield:
                    _shieldUntil = Time.time + duration;
                    break;
                case PowerUpType.Magnet:
                    _magnetUntil = Time.time + duration;
                    break;
                case PowerUpType.Bomb:
                    TriggerBomb();
                    break;
            }
        }

        private static void TriggerBomb()
        {
            var damage = BalanceConfig.Data.powerUps.bombDamage;
            foreach (var ball in Object.FindObjectsByType<BallTarget>(FindObjectsSortMode.None))
            {
                ball.TakeDamage(damage);
            }
        }
    }
}
