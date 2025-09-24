using System;

namespace SnakesAndLadders
{
    class Program
    {
        static void Main(string[] args)
        {
            string player1Rolls = "34512354612456";
            string player2Rolls = "65123412334514";

            Game game = new Game();

            int finalPos1 = game.PlayGame(player1Rolls);
            int finalPos2 = game.PlayGame(player2Rolls);

            Console.WriteLine($"Player 1 final position: {finalPos1}");
            Console.WriteLine($"Player 2 final position: {finalPos2}");
        }
    }
}
