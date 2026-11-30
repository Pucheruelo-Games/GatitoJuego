using NUnit.Framework;
using System.Linq;
using UnityEngine;
using UnityEngine.VFX;

namespace Code
{

    public class ExplosiveAttack : Attack
    {
        [SerializeField] private Vector2 direction;
        [SerializeField] private int damage;
        [SerializeField] private Transform origin;
        [SerializeField] private float range;
        [SerializeField] private float ExplosionRadius;
        [SerializeField] protected VisualEffect[] Particles;
        [SerializeField] private bool selfDestruct = false;

        public override void Init(float multiplier)
        {
            AttackMultiplier = multiplier;
        }

        public override bool IsEnemyInRange(out IDamageable target)
        {
            foreach (var hit in Physics2D.RaycastAll(origin.position, direction, range))
            {
                if (hit.collider.TryGetComponent(out IDamageable damageable) && damageable.AttackTag == TargetTag)
                {
                    target = damageable;
                    return true;
                }
            }
            target = null;
            return false;
        }

        public override void Perform()
        {
            foreach (var hit in Physics2D.OverlapCircleAll(origin.position, ExplosionRadius))
            {
                if (hit.TryGetComponent(out IDamageable damageable) && damageable.AttackTag == TargetTag)
                {
                    damageable.TakeDamage(Mathf.FloorToInt(damage * AttackMultiplier));
                }
            }
            if (Particles.Length > 0)
            {
                Particles[0].Play();
            }

            if (selfDestruct)
            {
                if (this.TryGetComponent(out MouseBehaviour mouseBehaviour))
                {
                    mouseBehaviour.Kill(false);
                }
            }
            
                
        }
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(origin.position, ExplosionRadius);
        }
    }
}