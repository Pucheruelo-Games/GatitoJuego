using UnityEngine;

namespace Code
{
    public abstract class Projectile : MonoBehaviour
    {
        [SerializeField] protected Rigidbody2D Rigidbody2D;
        [SerializeField] protected Transform Visuals;
        protected int Damage;
        protected float Velocity;
        protected float Range;
        protected Effect[] Effects;
        protected Vector2 InitialPosition;
        protected Vector2 Direction;
        protected AttackTag TargetTag;
        
        public void Init(int damage, float velocity, float range, 
            Effect[] effects, Vector2 initialPosition, Vector2 direction, AttackTag targetTag)
        {
            Damage = damage;
            Velocity = velocity;
            Range = range;
            Effects = effects;
            InitialPosition = initialPosition;
            Direction = direction;
            TargetTag = targetTag;
            if (direction.y < 0) Visuals.eulerAngles = new Vector3(0, 0, 180);
            OnInit();
        }

        protected virtual void OnInit()
        {
        }
    }
}