using System.Collections.Generic;

namespace SnakesAndLadders
{
    public class Game
    {
        private readonly Dictionary<int, int> snakes;
        private readonly Dictionary<int, int> ladders;

        public Game()
        {
            snakes = new Dictionary<int, int>()
            {
                { 99, 7 },
                { 92, 35 },
                { 70, 55 },
                { 52, 42 },
                { 25, 2 }
            };

            ladders = new Dictionary<int, int>()
            {
                { 3, 22 },
                { 6, 25 },
                { 20, 29 },
                { 27, 56 },
                { 72, 91 }
            };
        }

        public int PlayGame(string diceRolls)
        {
            int position = 0;

            foreach (char c in diceRolls)
            {
                int roll = (int)char.GetNumericValue(c);

                if (position + roll <= 100)
                {
                    position += roll;

                    if (ladders.ContainsKey(position))
                        position = ladders[position];
                    else if (snakes.ContainsKey(position))
                        position = snakes[position];
                }
            }

            return position;
        }
    }
}
