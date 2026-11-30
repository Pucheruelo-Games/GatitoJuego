using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Code
{
    public class Shop : MonoBehaviour
    {
        [SerializeField] private InventoryCard cardPrefab;
        [SerializeField] private ShopCardPack cardPackPrefab;
        [SerializeField] private RectTransform cardContainer;
        [SerializeField] private RectTransform selectedContainer;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private ShopSlot[] shopSlots;
        [SerializeField] private CardPack[] cardPacks;
        private InventoryCard _selectedCard;
        private List<InventoryCard> _cards = new();
        private InventoryCard _carriedCard;
        private ShopSlot _carriedCardSlot;
        private bool _movingCards;


        private void OnDestroy()
        {
            if (!GameManager.Instance) return;
            
            GameManager.Instance.OnCoinsChange -= UpdateCoinsText;
            GameManager.Instance.OnHealthChange -= UpdateHealthText;
        }

        private void UpdateCoinsText(int coins)
        {
            coinsText.text = coins.ToString();
        }
        
        private void UpdateHealthText(int health)
        {
            healthText.text = health.ToString();
        }

        public void SaveReturn()
        {
            List<CardData> cards = new List<CardData>();
            foreach (InventoryCard c in _cards) cards.Add(new (c.Card, c.Level));
            GameManager.Instance.Inventory = cards.ToArray();
            GameManager.Instance.SaveGame();
            GameManager.Instance.Return();
        }

        public void NextRound(Animator animator)
        {
            animator.SetTrigger("Pressed");
            NextRound();
        }

        public void NextRound()
        {
            List<CardData> cards = new List<CardData>();
            foreach (InventoryCard c in _cards) cards.Add(new (c.Card, c.Level));
            GameManager.Instance.Inventory = cards.ToArray();
            StartCoroutine(NextRoundWait());
        }

        IEnumerator NextRoundWait()
        {
            yield return new WaitForSeconds(1f);
            GameManager.Instance.NextRound();
        }

        private void Start()
        {
            GameManager.Instance.OnCoinsChange += UpdateCoinsText;
            GameManager.Instance.OnHealthChange += UpdateHealthText;
            UpdateCoinsText(GameManager.Instance.Coins);
            UpdateHealthText(GameManager.Instance.Health);
            foreach (CardData card in GameManager.Instance.Inventory)
            {
                AddCard(card);
            }

            foreach (ShopSlot slot in shopSlots)
            {
                slot.Init(cardPackPrefab, GetRandomPack());
            }
        }
        
        public CardPack GetRandomPack()
        {
            float totalChance = 0f;

            foreach (CardPack p in cardPacks)
            {
                totalChance += p.Chance;
            }
            
            if (totalChance <= 0f) return cardPacks[0];
            
            float random = UnityEngine.Random.Range(0f, totalChance);

            foreach (CardPack p in cardPacks)
            {
                random -= p.Chance;

                if (random <= 0f) return p;
            }
            
            return cardPacks[0];
        }

        private void Update()
        {
            if (_movingCards) return;
            if (GameManager.Instance.Paused) return;
            
            if (GetPointedCard(out var pointedCard))
            {
                if (!_carriedCard)
                {
                    if (_selectedCard)
                    {
                        _selectedCard.OnDeselected();
                    }

                    _selectedCard = pointedCard;
                    _selectedCard.OnSelected(selectedContainer);
                }
            }
            
            if (InputManager.Instance.Player.Click.WasPerformedThisFrame())
            {
                InventoryCard slotCard = null;
                MonoBehaviour slotItem = null;
                
                if (GetPointedShopSlot(out ShopSlot pointedSlot))
                {
                    pointedSlot.GetItem(out slotItem);
                }
                
                if (slotItem is InventoryCard iCard)
                {
                    slotCard = iCard;
                }
                
                if (pointedSlot && slotCard)
                {
                    _carriedCard = slotCard;
                    _carriedCardSlot = pointedSlot;
                }
                else if (pointedCard)
                {
                    _carriedCard = pointedCard;
                }
                else if (slotItem is ShopCardPack && pointedSlot.TryOpen(cardPrefab, out InventoryCard newCard))
                {
                    print(newCard.gameObject.name);
                            
                    if (_selectedCard)
                        _selectedCard.OnDeselected();
                            
                    if (_cards.Count < GameManager.Instance.CardSlots)
                    {
                        StartCoroutine(MoveCardAdding(pointedSlot));
                    }
                }
            }

            if (!_carriedCard) return;
            
            var canvasPos = InputManager.Instance.Player.Position.ReadValue<Vector2>();

            _carriedCard.OnCarriedUpdate(canvasPos);

            if (!InputManager.Instance.Player.Click.WasReleasedThisFrame()) return;
            
            bool carriedIsPlayer = _cards.Contains(_carriedCard);
                
            if (GetPointedShopSlot(out var slot))
            {
                if (slot == _carriedCardSlot)
                {
                    if (_cards.Count < GameManager.Instance.CardSlots)
                    {
                        StartCoroutine(MoveCardAdding(slot));
                    }
                }
                else if (carriedIsPlayer)
                {
                    if (slot.GetItem(out var item) &&
                        item is InventoryCard otherCard &&
                        otherCard.Card == _carriedCard.Card)
                    {
                        otherCard.Level += _carriedCard.Level;
                        _cards.Remove(_carriedCard);
                        _carriedCard.OnDeselected();
                        Destroy(_carriedCard.gameObject);
                    }
                    else
                    {
                        StartCoroutine(MoveCardsBetweenPlayerAndSlot(_carriedCard,slot));
                    }
                }
                else if (_carriedCardSlot)
                {
                    if (slot.GetItem(out var item) &&
                        item is InventoryCard otherCard &&
                        otherCard.Card == _carriedCard.Card)
                    {
                        otherCard.Level += _carriedCard.Level;
                        _carriedCardSlot.SetCard(null);
                        _carriedCard.OnDeselected();
                        Destroy(_carriedCard.gameObject);
                    }
                    else
                    {
                        StartCoroutine(MoveCardsBetweenSlots(slot, _carriedCardSlot));
                    }
                }
            }
            else if (GetPointedCard(out var otherCard, _carriedCard) && _cards.Contains(otherCard))
            {
                if (!carriedIsPlayer && _carriedCardSlot)
                {
                    if (_carriedCard.Card == otherCard.Card)
                    {
                        otherCard.Level += _carriedCard.Level;
                        _carriedCardSlot.SetCard(null);
                        _carriedCard.OnDeselected();
                        Destroy(_carriedCard.gameObject);
                    }
                    else if (_cards.Count < GameManager.Instance.CardSlots)
                    {
                        StartCoroutine(MoveCardAdding(_carriedCardSlot));
                    }
                    else
                    {
                        StartCoroutine(MoveCardsBetweenPlayerAndSlot(otherCard,_carriedCardSlot));
                    }
                }
                else if (carriedIsPlayer)
                {
                    if (_carriedCard.Card == otherCard.Card)
                    {
                        otherCard.Level += _carriedCard.Level;
                        _cards.Remove(_carriedCard);
                        _carriedCard.OnDeselected();
                        Destroy(_carriedCard.gameObject);
                    }
                    else
                    {
                        StartCoroutine(MoveCardsBetweenPlayer(_carriedCard, otherCard));
                    }
                }
            }
                
            if (!_movingCards)
            {
                _carriedCard.OnDeselected();
            }
                
            _carriedCard = null;
            _carriedCardSlot = null;
        }

        IEnumerator MoveCardAdding(ShopSlot slot)
        {
            _movingCards = true;
            print("[Shop] move adding");
            InventoryCard iCard;

            if (slot.GetItem(out var item) && item is InventoryCard c)
            {
                iCard = c;
            }
            else
            {
                _movingCards = false;
                yield break;
            }
            
            Vector3 startPos = iCard.VisualPosition;
            iCard.transform.SetParent(cardContainer);
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(cardContainer);
            _cards.Add(iCard);
            slot.SetCard(null);
            yield return iCard.MoveVisualsFrom(startPos, 0.3f);
            _movingCards = false;
        }

        IEnumerator MoveCardsBetweenPlayerAndSlot(InventoryCard playerCard, ShopSlot slot)
        {
            _movingCards = true;
            print("[Shop] move between player and slot");
            int playerCardIndex = _cards.IndexOf(playerCard);
            if (playerCardIndex == -1)
            {
                _movingCards = false;
                yield break;
            }
            
            float time = 0.3f;

            if (!slot.GetItem(out var item))
            {
                slot.SetCard(playerCard);
                _cards.RemoveAt(playerCardIndex);
                Vector3 startPos = playerCard.VisualPosition;
                playerCard.OnDeselected();
                yield return StartCoroutine(playerCard.MoveVisualsFrom(startPos, time));
                _movingCards = false;
                yield break;
            }

            if (item is not InventoryCard slotCard)
            {
                _movingCards = false;
                yield break;
            }

            _cards[playerCardIndex] = slotCard;
            
            Vector3 playerStartPos = playerCard.VisualPosition;
            Vector3 otherStartPos = slotCard.VisualPosition;
            
            slot.SetCard(playerCard);
            
            slotCard.transform.SetParent(cardContainer);
            slotCard.transform.SetSiblingIndex(playerCardIndex);
            
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(cardContainer);
            
            StartCoroutine(playerCard.MoveVisualsFrom(playerStartPos, time));
            yield return StartCoroutine(slotCard.MoveVisualsFrom(otherStartPos, time));
            
            _movingCards = false;
        }

        IEnumerator MoveCardsBetweenPlayer(InventoryCard iCard1, InventoryCard iCard2)
        {
            _movingCards = true;
            print("[Shop] move between player");
            int iCard1Index = _cards.IndexOf(iCard1);
            int iCard2Index = _cards.IndexOf(iCard2);
            if (iCard1Index == -1 || iCard2Index == -1)
            {
                _movingCards = false;
                yield break;
            }
            float time = 0.3f;
            
            Vector3 iCard1StartPos = iCard1.VisualPosition;
            Vector3 iCard2StartPos = iCard2.VisualPosition;
            
            _cards[iCard1Index] = iCard2;
            _cards[iCard2Index] = iCard1;
            
            iCard1.OnDeselected();
            iCard2.OnDeselected();
            
            iCard1.transform.SetSiblingIndex(iCard2Index);
            iCard2.transform.SetSiblingIndex(iCard1Index);
            
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(cardContainer);
            
            StartCoroutine(iCard1.MoveVisualsFrom(iCard1StartPos, time));
            yield return StartCoroutine(iCard2.MoveVisualsFrom(iCard2StartPos, time));
            _movingCards = false;
        }

        IEnumerator MoveCardsBetweenSlots(ShopSlot slot1, ShopSlot slot2)
        {
            _movingCards = true;
            print($"[Shop] move between slots '{slot1.name}' - '{slot2.name}'");
            InventoryCard iCard1 = null;
            InventoryCard iCard2 = null;
            
            float time = 0.3f;
            
            if (slot1.GetItem(out var item1) && item1 is InventoryCard c1)
            {
                iCard1 = c1;
            }
            
            if (slot2.GetItem(out var item2) && item2 is InventoryCard c2)
            {
                iCard2 = c2;
            }
            
            Vector3? startPos1 = iCard1 ? iCard1.VisualPosition : null;
            Vector3? startPos2 = iCard2 ? iCard2.VisualPosition : null;
            
            if (iCard1) iCard1.OnDeselected();
            if (iCard2) iCard2.OnDeselected();
            
            slot1.SetCard(iCard2);
            slot2.SetCard(iCard1);
            
            if (startPos1 != null) 
                StartCoroutine(iCard1.MoveVisualsFrom((Vector3)startPos1, time));
            
            if (startPos2 != null) 
                StartCoroutine(iCard2.MoveVisualsFrom((Vector3)startPos2, time));

            yield return new WaitForSeconds(time);
            _movingCards = false;
        }

        private static bool GetPointedCard(out InventoryCard card, params InventoryCard[] ignoredCards)
        {
            var eventData = new PointerEventData(EventSystem.current);
            eventData.position = InputManager.Instance.Player.Position.ReadValue<Vector2>();
            List<RaycastResult> result = new();
            EventSystem.current.RaycastAll(eventData, result);
            foreach (var hit in result)
            {
                if (!hit.gameObject.TryGetComponent(out InventoryCard c))
                    continue;
                
                if (ignoredCards.Contains(c))
                    continue;
                
                card = c;
                return true;
            }

            card = null;
            return false;
        }

        private static bool GetPointedShopSlot(out ShopSlot slot)
        {
            var eventData = new PointerEventData(EventSystem.current);
            eventData.position = InputManager.Instance.Player.Position.ReadValue<Vector2>();
            List<RaycastResult> result = new();
            EventSystem.current.RaycastAll(eventData, result);
            foreach (var hit in result)
            {
                if (!hit.gameObject.TryGetComponent(out ShopSlot s))
                    continue;
                
                slot = s;
                print(slot.gameObject.name);
                return true;
            }

            slot = null;
            return false;
        }
        
        public bool AddCard(CardData cd) => AddCard(cd.Card, cd.Level);
        
        public bool AddCard(Card card, int level)
        {
            if (!card) return false;
            InventoryCard newCard = Instantiate(cardPrefab, cardContainer);
            newCard.Init(card, level);
            _cards.Add(newCard);
            return true;
        }
    }
}