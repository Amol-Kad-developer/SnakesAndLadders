using Xunit;

namespace SnakesAndLadders.Tests
{
    public class GameTests
    {
        private readonly Game _game;

        public GameTests()
        {
            _game = new Game();
        }

        [Fact]
        public void Test_LadderMove()
        {
            int result = _game.PlayGame("3");
            Assert.Equal(22, result); 
        }

        [Fact]
        public void Test_SnakeMove()
        {
            int result = _game.PlayGame("9999");
            Assert.True(result < 100); 
        }

        [Fact]
        public void Test_NoSnakeOrLadder()
        {
            int result = _game.PlayGame("4");
            Assert.Equal(4, result);
        }

        [Fact]
        public void Test_MultipleMoves()
        {
            int result = _game.PlayGame("345");
            Assert.Equal(31, result); 
        }
    }
}
