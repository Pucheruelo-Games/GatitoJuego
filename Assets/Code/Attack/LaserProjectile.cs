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
        protected override void OnInit()
        {
            _damagedTargets = new HashSet<IDamageable>();
            if (length > 0) StartCoroutine(Laser());
        }

        public void LaserTrailInit(int damage, float velocity, float range, 
            Effect[] effects, Vector2 initialPosition, Vector2 direction, AttackTag targetTag, 
            HashSet<IDamageable> damagedTargets)
        {
            Damage = damage;
            Velocity = velocity;
            Range = range;
            Effects = effects;
            InitialPosition = initialPosition;
            Direction = direction;
            TargetTag = targetTag;
            if (direction.y < 0) Visuals.eulerAngles = new Vector3(0, 0, 180);
            _damagedTargets = damagedTargets;
        }
        
        private IEnumerator Laser()
        {
            for (int i = 0; i < length; i++)
            {
                var newProjectile = Instantiate(this);
                newProjectile.transform.position = InitialPosition;
                newProjectile.LaserTrailInit(Damage, Velocity, Range, Effects, InitialPosition, Direction, TargetTag, _damagedTargets);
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
