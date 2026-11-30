using UnityEngine;

namespace Code
{
    public abstract class SpellBehaviour : MonoBehaviour
    {
        [SerializeField] private float destroyTime = 0.5f;
        protected abstract void OnCast(int level = 1, params Tile[] tiles);

        public void Cast(int level = 1, params Tile[] tiles)
        {
            Destroy(gameObject, destroyTime);
            OnCast(level, tiles);
        }
    }
}