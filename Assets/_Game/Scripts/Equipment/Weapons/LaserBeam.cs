using BallBallSlice.Core;
using BallBallSlice.Equipment;
using UnityEngine;

namespace BallBallSlice.Equipment.Weapons
{
    // Lazer, mermi dogurmak yerine surekli acik bir isin: periyodik olarak (1/tickRate saniyede bir)
    // isinin uzerindeki her IDamageable'a sabit "damage" miktari uyguluyor, boylece DPS'i diger
    // silahlarla ayni formule (damage * fireRate) sahip oluyor (bkz. AutoFire).
    public class LaserBeam : MonoBehaviour
    {
        [SerializeField] private float width = 0.3f;
        [SerializeField] private float range = 40f;

        private int _damage;
        private float _tickRate;
        private float _cooldown;
        private Transform _origin;
        private Transform _visual;

        private void Awake()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "LaserVisual";
            go.transform.SetParent(transform, false);
            Destroy(go.GetComponent<Collider>());
            var renderer = go.GetComponent<Renderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            renderer.material = new Material(shader) { color = new Color(1f, 0.25f, 0.3f, 0.85f) };
            _visual = go.transform;

            SetActiveState(false);
        }

        public void Configure(Transform origin, int damage, float tickRate)
        {
            _origin = origin;
            _damage = damage;
            _tickRate = Mathf.Max(0.01f, tickRate);
        }

        public void SetActiveState(bool active)
        {
            gameObject.SetActive(active);
        }

        private void Update()
        {
            if (_origin == null)
            {
                return;
            }

            transform.position = _origin.position + Vector3.up * (range * 0.5f);
            _visual.localScale = new Vector3(width, range, width);

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f)
            {
                return;
            }

            _cooldown = 1f / _tickRate;
            DealDamageTick();
        }

        private void DealDamageTick()
        {
            var hits = Physics.OverlapBox(
                _origin.position + Vector3.up * (range * 0.5f),
                new Vector3(width * 0.5f, range * 0.5f, width * 0.5f));

            foreach (var hit in hits)
            {
                var target = hit.GetComponent<IDamageable>();
                if (target == null)
                {
                    continue;
                }

                target.TakeDamage(_damage);
                UltimateController.Instance?.AddCharge(_damage);
            }
        }
    }
}
