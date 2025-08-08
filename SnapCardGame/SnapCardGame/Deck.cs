using System;
using System.Collections.Generic;

namespace SnapCardGame
{
    public class Deck
    {
        static readonly string[] Faces = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };
        public static readonly Random random = new Random();

        public int GetNumberOfDeck(string input, int min)
        {
            int value;
            do
            {
                Console.Write(input);
            } while (!int.TryParse(Console.ReadLine(), out value) || value < min);
            return value;
        }

        public MatchConditions GetMatchCondition()
        {
            Console.WriteLine("Please choose the match condition:");
            Console.WriteLine("1. Match by Face");
            Console.WriteLine("2. Match by Suit");
            Console.WriteLine("3. Match by Both (Face and Suit)");

            while (true)
            {
                Console.Write("Enter your choice (1-3): ");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1": return MatchConditions.Face;
                    case "2": return MatchConditions.Suit;
                    case "3": return MatchConditions.Both;
                }
            }
        }

        public List<Card> GenerateDeck(int packs)
        {
            List<Card> deck = new List<Card>();
            for (int i = 0; i < packs; i++)
            {
                foreach (string face in Faces)
                {
                    foreach (Suit suit in Enum.GetValues(typeof(Suit)))
                    {
                        deck.Add(new Card(face, suit));
                    }
                }
            }
            return deck;
        }

        public void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
