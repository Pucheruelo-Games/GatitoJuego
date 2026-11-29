using UnityEngine;
using UnityEngine.UI;

namespace Code
{
    public class ShopCardPack : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private Animator animator;
        private CardPack _pack;
        private bool _opened = false;

        public void Init(CardPack pack)
        {
            _pack = pack;
            image.sprite = _pack.Icon;
        }

        public bool TryOpen(out Card card)
        {
            card = null;
            
            if (_opened) return false;
            
            if (GameManager.Instance.Coins < _pack.Cost) return false;

            GameManager.Instance.Coins -= _pack.Cost;

            card = _pack.GetRandomCard();

            if (!card) return false;
            
            _opened = true;
            if (animator)
            {
                animator.SetTrigger("Open");
                Destroy(gameObject, 2f);
            }
            else
            {
                Destroy(this.gameObject);
            }

            return true;
        }
    }
}