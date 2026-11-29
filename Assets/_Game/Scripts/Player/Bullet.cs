using UnityEngine;

namespace BallBallSlice.Player
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float lifetime = 3f;

        private Vector3 _velocity;

        public void Launch(Vector3 velocity)
        {
            _velocity = velocity;
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.position += _velocity * Time.deltaTime;
        }
    }
}
