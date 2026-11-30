using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

namespace Code
{
    public class ShootAttack : Attack
    {
        [SerializeField] private int damage;
        [SerializeField] private float velocity;
        [SerializeField] private float range;
        [SerializeField] private Effect[] effects;
        [SerializeField] private Vector2 direction;
        [SerializeField] private Transform origin;
        [SerializeField] private Projectile projectile;
        [SerializeField] protected VisualEffect[] Particles;
        private bool effectsInit = false;

        public override void Init(float multiplier)
        {
            AttackMultiplier = multiplier;
            foreach (Effect e in effects)
            {
                if (e.effectType != EffectType.Poison) 
                    continue;
                
                e.level = Mathf.FloorToInt(e.level * AttackMultiplier);
            }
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
            var newProjectile = Instantiate(projectile);
            newProjectile.transform.position = origin.position;
            
            newProjectile.Init(Mathf.FloorToInt(damage * AttackMultiplier), velocity, range, effects, origin.position, direction, TargetTag);
            if (Particles.Length > 0) Particles[0].Play();
        }
        
        private void OnDrawGizmos()
        {
            if (!origin) return;
            Gizmos.color = Color.red;
            Gizmos.DrawRay(origin.position, direction * range);
        }
    }
}