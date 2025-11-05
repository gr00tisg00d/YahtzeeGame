namespace Yahtzee
{
    public class Die
    {
        private readonly Random _random;
        public int Value { get; private set; }

        public Die()
        {
            _random = new Random();
            Value = 1; // Initial value.
        }

        public void Roll()
        {
            Value = _random.Next(1, 7); // Randomly generate a number inclusively between the range of 1-6
        }

        public void DisplayRoll()
        {
            Console.WriteLine(Value);
        }
    }
}