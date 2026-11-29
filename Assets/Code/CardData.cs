namespace Code
{
    public struct CardData
    {
        public Card Card;
        public int Level;

        public CardData(Card card, int level)
        {
            Card = card;
            Level = level;
        }
    }
}