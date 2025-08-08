using System;
using System.Collections.Generic;

namespace SnapCardGame
{
    public class GameSimulation
    {
        List<Card> player1Cards = new List<Card>();
        List<Card> player2Cards = new List<Card>();

        public void PlayGame(List<Card> lstDeck, MatchConditions matchCondition)
        {
            List<Card> playedPile = new List<Card>();

            Card previousCard = null;

            foreach (Card currentCard in lstDeck)
            {
                if (matchCondition == MatchConditions.Face)
                    Console.WriteLine($"Played Card Face: {currentCard.Face}");
                if (matchCondition == MatchConditions.Suit)
                    Console.WriteLine($"Played Card Suit: {currentCard.Suit}");
                if (matchCondition == MatchConditions.Both)
                    Console.WriteLine($"Played Card Face: {currentCard.Face}, Played Card Suit:  {currentCard.Suit}");
                playedPile.Add(currentCard);

                if (previousCard != null && currentCard.Matches(previousCard, matchCondition))
                {
                    int snapWinner = Deck.random.Next(2); // 0 or 1
                    Console.WriteLine("-------------------------------------------");
                    Console.WriteLine($"! Player {(snapWinner + 1)} wins this round ({playedPile.Count} cards)");
                    Console.WriteLine("-------------------------------------------");
                    if (snapWinner == 0)
                        player1Cards.AddRange(playedPile);
                    else
                        player2Cards.AddRange(playedPile);

                    playedPile.Clear();
                    previousCard = null;
                }
                else
                {
                    previousCard = currentCard;
                }
            }

            DeclareWinner();
        }

        public void DeclareWinner()
        {
            Console.WriteLine("\n--- Game Over ---");
            Console.WriteLine($"Player 1 total cards: {player1Cards.Count}");
            Console.WriteLine($"Player 2 total cards: {player2Cards.Count}");

            if (player1Cards.Count > player2Cards.Count)
                Console.WriteLine("🏆 Player 1 wins!");
            else if (player2Cards.Count > player1Cards.Count)
                Console.WriteLine("🏆 Player 2 wins!");
            else
                Console.WriteLine("🤝 It's a draw!");
        }
    }
}
