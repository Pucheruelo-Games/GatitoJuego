using System;
using UnityEngine;

namespace Code
{
    [CreateAssetMenu(fileName = "CardPack", menuName = "Card/CardPack")]
    public class CardPack : ScriptableObject
    {
        [SerializeField] private Sprite icon;
        public Sprite Icon => icon;
        [SerializeField, Range(0f,100f)] private float chance;
        public float Chance => chance;
        [SerializeField] private int minRound;
        public int MinRound => minRound;
        [SerializeField] private int cost;
        public int Cost => cost;
        [SerializeField] private CardPoolEntry[] cardPool;

        public Card GetRandomCard()
        {
            float totalChance = 0f;

            foreach (CardPoolEntry e in cardPool)
            {
                totalChance += e.chance;
            }
            
            if (totalChance <= 0f) return cardPool[0].card;
            
            float random = UnityEngine.Random.Range(0f, totalChance);

            foreach (CardPoolEntry e in cardPool)
            {
                random -= e.chance;
                
                if (random <= 0f) return e.card;
            }
            
            return cardPool[0].card;
        }
        
        [Serializable]
        public struct CardPoolEntry
        {
            [SerializeField] public Card card;
            [SerializeField, Range(0f,100f)] public float chance;
        } 
    }
}