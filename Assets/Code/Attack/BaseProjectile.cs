using System;
using UnityEngine;

namespace Code
{
    public class BaseProjectile : Projectile
    {
        private void FixedUpdate()
        {
            Rigidbody2D.linearVelocity = Velocity * Direction;
            if (Vector2.Distance(transform.position, InitialPosition) >= Range) Despawn();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out IDamageable damageable)) return;
            if (damageable.AttackTag != TargetTag) return;

            damageable.TakeDamage(Damage, Effects);
            Despawn();
        }
        
        private void Despawn()
        {
            Destroy(gameObject);
        }
    }
}