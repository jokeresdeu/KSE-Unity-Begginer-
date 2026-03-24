using UnityEngine;

namespace UkraineVsZombies
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float _speed = 10f;
        [SerializeField] private float _lifetime = 3f;
        [SerializeField] private float _hitRadius = 0.35f;
        [Tooltip("Add e.g. 180 if the sprite faces opposite to the velocity vector.")]
        [SerializeField] private float _rotationOffsetDegrees;

        private Enemy _target;
        private float _damage;
        private float _timer;

        public void Initialize(Enemy target, float damage)
        {
            _target = target;
            _damage = damage;
            _timer = _lifetime;
        }

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            if (_target == null || !_target.IsAlive)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 direction = (_target.transform.position - transform.position).normalized;
            float step = _speed * Time.deltaTime;
            float hitDist = _hitRadius + step;
            if (Vector2.Distance(transform.position, _target.transform.position) <= hitDist)
            {
                _target.TakeDamage(_damage);
                Destroy(gameObject);
                return;
            }

            transform.position += direction * step;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + _rotationOffsetDegrees;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Enemy enemy) && enemy == _target)
            {
                enemy.TakeDamage(_damage);
                Destroy(gameObject);
            }
        }
    }
}
