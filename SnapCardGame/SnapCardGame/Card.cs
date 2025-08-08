namespace SnapCardGame
{
    public class Card
    {
        public string Face { get; set; }
        public Suit Suit { get; set; }

        public Card(string face, Suit suit) { 
            Face = face;
            Suit = suit;
        }

        public bool Matches(Card card, MatchConditions condition)
        {
            switch (condition)
            {
                case MatchConditions.Face:
                    return this.Face == card.Face;
                case MatchConditions.Suit:
                    return this.Suit == card.Suit;                    
                case MatchConditions.Both:
                    return (this.Face == card.Face && this.Suit == card.Suit);
                default:
                    return false;
            }
        }

    }
}
