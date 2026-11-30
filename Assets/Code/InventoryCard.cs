using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code
{
    public class InventoryCard : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Image cooldownMask;
        [SerializeField] private RectTransform visualRect;
        public Vector3 VisualPosition => visualRect.position;
        private Card _card;
        public Card Card => _card;
        private float _cooldown = 0f;
        private Vector2 _visualsStartPosition;
        private int _level = 1;
        [SerializeField] private Animator animator;

        public int Level
        {
            get => _level;
            set
            {
                if (value < _level || value < 1) return;
                _level = value;
                levelText.text = _level == 1 ? "" : $"Lv. {_level}";
                if (animator) animator.SetTrigger("Upgrade");
            }
        } 

        public void Init(Card card, int level = 1)
        {
            _card = card;
            iconImage.sprite = card.Icon;
            nameText.text = card.DisplayName;
            costText.text = card.Cost.ToString();
            cooldownMask.fillAmount = Mathf.Clamp01(_cooldown / _card.Cooldown);
            _level = level > 1 ? level : 1;
            levelText.text = _level == 1 ? "" : $"Lv. {_level}";
        }

        private void Update()
        {
            if (_cooldown > 0f)
            {
                _cooldown -= Time.deltaTime;
                cooldownMask.fillAmount = Mathf.Clamp01(_cooldown / _card.Cooldown);
                if (_cooldown <= 0f) _cooldown = 0f;
            }
        }

        public void OnSelected(RectTransform container)
        {
            visualRect.SetParent(container);
            _visualsStartPosition = visualRect.position + Vector3.up * 20f;
            visualRect.position = _visualsStartPosition;
        }

        public void OnDeselected()
        {
            visualRect.SetParent(transform);
            visualRect.localPosition = Vector3.zero;
        }

        public void OnCarriedUpdate(Vector2 canvasPos)
        {
            visualRect.position = canvasPos;
        }

        public IEnumerator MoveVisualsFrom(Vector3 canvasStartPos, float time)
        {
            visualRect.SetParent(transform);
            visualRect.position = canvasStartPos;
            var endPos = Vector3.zero;
            var startPos = visualRect.localPosition;
            float timer = 0f;
            while (timer < time)
            {
                float t = Mathf.Clamp01(timer / time);
                visualRect.localPosition = Vector3.Lerp(startPos, endPos, t);
                yield return null;
                timer += Time.deltaTime;
            }
            
            visualRect.localPosition = endPos;
        }

        public void OnCarriedUpdate(Tile[] tiles, Vector2 canvasPos, PreviewHandler handler, bool drop = false)
        {
            bool available = _cooldown <= 0f && GameManager.Instance.Coins >= _card.Cost;

            if (tiles != null && (_card is CatCard || (_card is SpellCard s && s.CatPreventCast)))
            {
                foreach (var t in tiles)
                {
                    if (t.Cat)
                    {
                        available = false;
                        break;
                    }
                }
            }

            if (drop)
            {
                visualRect.gameObject.SetActive(true);
                visualRect.position = _visualsStartPosition;
                handler.ReleasePreview();

                if (!available) return;
                if (tiles == null) return;
                    
                if (_card is CatCard catCard)
                {
                    var cat = Instantiate(catCard.Cat);
                    cat.Init(_level, tiles);
                }
                else if (_card is SpellCard spellCard)
                {
                    var spell = Instantiate(spellCard.Spell);
                    spell.Cast(_level, tiles);
                }
                GameManager.Instance.Coins -= _card.Cost;
                _cooldown = _card.Cooldown;
            }
            else
            {
                visualRect.position = canvasPos;
                if (tiles == null)
                {
                    visualRect.gameObject.SetActive(true);
                    handler.ReleasePreview();
                }
                else
                {
                    visualRect.gameObject.SetActive(false);
                    handler.Init(available, tiles);
                    _card.GeneratePreview(handler);
                }
            }
        }

        
        
    }
}