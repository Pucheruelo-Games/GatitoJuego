using System.Collections;
using Code;
using System.Collections.Generic;
using UnityEngine;

namespace Code
{
    public class LaserProjectile : Projectile
    {
        [SerializeField] private int length = 0;
        private HashSet<IDamageable> _damagedTargets;
        public void OnInit()
        {
            if (length > 0) StartCoroutine(Laser());
            _damagedTargets = new HashSet<IDamageable>();
        }
        
        
        private IEnumerator Laser()
        {
            HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
            for (int i = 0; i < length; i++)
            {
                var newProjectile = Instantiate(this);
                newProjectile.transform.position = InitialPosition;
                newProjectile._damagedTargets = _damagedTargets;
                yield return new WaitForSeconds(0.1f);
            }
            
        }

        private void FixedUpdate()
        {
            Rigidbody2D.linearVelocity = Velocity * Direction;
            if (Vector2.Distance(transform.position, InitialPosition) >= Range) Despawn();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out IDamageable damageable)) return;
            if (damageable.AttackTag != TargetTag) return;
            if(!_damagedTargets.Add(damageable)) return;
            damageable.TakeDamage(Damage);
        }

        private void Despawn()
        {
            Destroy(gameObject);
        }
    }
}
