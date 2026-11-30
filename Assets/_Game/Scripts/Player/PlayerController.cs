using BallBallSlice.Equipment;
using UnityEngine;

namespace BallBallSlice.Player
{
    [DisallowMultipleComponent]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float followSharpness = 25f;
        [SerializeField] private float halfRangeX = 3.2f;

        private Camera _camera;
        private float _targetX;
        private bool _isDragging;

        private void Awake()
        {
            _camera = Camera.main;
            _targetX = transform.position.x;
        }

        private void Update()
        {
            HandleInput();

            var position = transform.position;
            var t = 1f - Mathf.Exp(-followSharpness * PlayerStats.MoveSpeedMultiplier * Time.deltaTime);
            position.x = Mathf.Lerp(position.x, _targetX, t);
            transform.position = position;
        }

        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                _isDragging = true;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                _isDragging = false;
            }

            if (!_isDragging || _camera == null)
            {
                return;
            }

            var screenPoint = Input.mousePosition;
            var distanceToPlayer = Mathf.Abs(_camera.transform.position.z - transform.position.z);
            var worldPoint = _camera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, distanceToPlayer));
            _targetX = Mathf.Clamp(worldPoint.x, -halfRangeX, halfRangeX);
        }
    }
}
