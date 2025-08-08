using System;
using System.Collections.Generic;

namespace SnapCardGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-------------------Welcome to the Snap! Simulation------------");
            
            Deck deckObj = new Deck();  
            GameSimulation gameSimulation = new GameSimulation();

            // Get the input from used for number of packs
            int numPacks = deckObj.GetNumberOfDeck("Enter number of card packs to use: ", min: 1);

            // Get the input from user for match condition
            MatchConditions matchCondition = deckObj.GetMatchCondition();

            // Generate the deck and shuffle it
            List<Card> deck = deckObj.GenerateDeck(numPacks);
            deckObj.Shuffle(deck);

            // Play game with selecting random cards
            gameSimulation.PlayGame(deck,matchCondition);

            Console.ReadLine();
        }
    }
}
