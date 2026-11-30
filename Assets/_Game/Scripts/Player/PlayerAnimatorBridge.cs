using BallBallSlice.Core;
using UnityEngine;

namespace BallBallSlice.Player
{
    // Kenney "Animated Characters Protagonists" modelindeki Legacy klipleri (idle/run/shoot/death/
    // punch) oyun durumuna gore oynatir. Mecanim Animator/AnimatorController yerine basit Legacy
    // Animation bileseni kullaniliyor (bkz. CharacterModelImportSettings, DECISIONS.md) - boylece
    // ayri model+animasyon FBX'leri arasinda Avatar eslestirmesi gerekmiyor.
    public class PlayerAnimatorBridge : MonoBehaviour
    {
        private const float MoveSpeedThreshold = 0.15f;
        private const float HitFlinchDuration = 0.35f;

        [SerializeField] private Animation characterAnimation;

        private float _lastX;
        private bool _isDead;
        private float _hitFlinchUntil;

        private void Awake()
        {
            _lastX = transform.position.x;
        }

        private void Start()
        {
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.Died += OnDied;
                PlayerHealth.Instance.LivesChanged += OnLivesChanged;
            }
        }

        private void OnDestroy()
        {
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.Died -= OnDied;
                PlayerHealth.Instance.LivesChanged -= OnLivesChanged;
            }
        }

        private void Update()
        {
            if (_isDead || characterAnimation == null)
            {
                return;
            }

            var deltaX = transform.position.x - _lastX;
            _lastX = transform.position.x;
            var speed = Time.deltaTime > 0f ? Mathf.Abs(deltaX) / Time.deltaTime : 0f;

            if (Time.time < _hitFlinchUntil)
            {
                return;
            }

            var desiredClip = speed > MoveSpeedThreshold ? "run" : "shoot";
            if (!characterAnimation.IsPlaying(desiredClip))
            {
                characterAnimation.CrossFade(desiredClip, 0.15f);
            }
        }

        private void OnLivesChanged(int lives)
        {
            if (_isDead || characterAnimation == null)
            {
                return;
            }

            _hitFlinchUntil = Time.time + HitFlinchDuration;
            characterAnimation.CrossFade("punch", 0.05f);
        }

        private void OnDied()
        {
            _isDead = true;
            if (characterAnimation != null)
            {
                characterAnimation.CrossFade("death", 0.1f);
            }
        }
    }
}
