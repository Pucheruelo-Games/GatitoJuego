using UnityEngine;

namespace Code
{
    public class ShopSlot : MonoBehaviour
    {
        [SerializeField] private RectTransform itemPosition;
        public RectTransform ItemPosition => itemPosition;
        private ShopCardPack _pack;
        private InventoryCard _card;
        
        public void Init(ShopCardPack packPrefab, CardPack pack)
        {
            ShopCardPack newPack = Instantiate(packPrefab, transform);
            newPack.Init(pack);
            _pack = newPack;
            newPack.transform.position = itemPosition.position;
        }

        public bool SetCard(InventoryCard card)
        {
            if (_pack) return false;
            _card = card;
            if (!_card) return true;
            _card.transform.SetParent(transform);
            _card.transform.position = itemPosition.position;
            return true;
        }

        public bool GetItem(out MonoBehaviour item)
        {
            item = null;

            if (_card)
            {
                item = _card;
                return true;
            }
            
            if (_pack)
            {
                item = _pack;
                return true;
            }
            
            return false;
        }

        public bool TryOpen(InventoryCard cardPrefab, out InventoryCard card)
        {
            card = null;
            if (!_pack) return false;

            if (_pack.TryOpen(out Card c))
            {
                _pack = null;
                
                InventoryCard newCard = Instantiate(cardPrefab, transform);
                newCard.Init(c);
                newCard.transform.position = itemPosition.position;
                _card = newCard;
                
                card = newCard;
                
                return true;
            }
            return false;
        }
        
        
    }
}