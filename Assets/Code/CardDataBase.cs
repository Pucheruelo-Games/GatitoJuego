using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code
{
    [Serializable]
    public struct CardDictionary
    {
        public CardEntry[] Entries;

        public int GetId(Card c)
        {
            foreach ((var id, var card) in Entries)
            {
                if (card == c) return id;
            }

            return -1;
        }

        public bool Contains(Card c)
        {
            foreach ((var id, var card) in Entries)
            {
                if (card == c) return true;
            }
            return false;
        }
        
        public bool ContainsID(int i)
        {
            foreach ((var id, var card) in Entries)
            {
                if (id == i) return true;
            }
            return false;
        }

        public int[] IDs
        {
            get
            {
                List<int> ids = new();
                foreach ((var id, var card) in Entries)
                {
                    ids.Add(id);
                }
                return ids.ToArray();
            }
        }

        public Card GetCard(int i)
        {
            foreach ((var id, var card) in Entries)
            {
                if (id == i) return card;
            }

            return null;
        }
    }
    [Serializable]
    public struct CardEntry
    {
        public int ID;
        public Card Card;

        public CardEntry(int id, Card card)
        {
            ID = id;
            Card = card;
        }

        public void Deconstruct(out int i, out Card card)
        {
            i = ID;
            card = Card;
        }
    }

    [CreateAssetMenu(fileName = "GameData", menuName = "GameData")]
    public class CardDataBase : ScriptableSingleton<CardDataBase>
    {
        [SerializeField] private CardDictionary cardDictionary;

        [ContextMenu("LoadCards")]
        private void LoadCards()
        {
            List<Card> newCards = new();
            foreach (string guid in AssetDatabase.FindAssets("t:Card"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                newCards.Add(AssetDatabase.LoadAssetAtPath<Card>(path));
            }

            cardDictionary.Entries = new CardEntry[newCards.Count];
            for (int i = 0; i < newCards.Count; i++)
            {
                cardDictionary.Entries[i] = new CardEntry()
                {
                    ID = i, Card = newCards[i]
                };
            }
        }
        
        [ContextMenu("Update Database")]
        public void UpdateDatabase()
        {
            int id = Mathf.Max(cardDictionary.IDs) + 1;
            List<CardEntry> newCards = new();
            foreach (string guid in AssetDatabase.FindAssets("t:Card"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                Card card = AssetDatabase.LoadAssetAtPath<Card>(path);
                
                if (cardDictionary.Contains(card)) continue;
                
                newCards.Add(new CardEntry(id, card));
            }

            cardDictionary.Entries = cardDictionary.Entries.Concat(newCards).ToArray();
        }

        public int GetCardID(Card card)
        {
            return cardDictionary.GetId(card);
        }

        public Card GetCard(int cardID)
        {
            return cardDictionary.GetCard(cardID);
        }

        public Card[] GetCards(params int[] ids)
        {
            List<Card> cards = new();
            foreach (int id in ids)
            {
                Card c = cardDictionary.GetCard(id);
                if (c) cards.Add(c);
            }
            return cards.ToArray();
        }

        public int[] GetCardIDs(params Card[] cards)
        {
            int[] cardIds = new int[cards.Length];
            for (int i = 0; i < cards.Length; i++)
            {
                cardIds[i] = cardDictionary.GetId(cards[i]);
            }
            return cardIds;
        }
    }
}