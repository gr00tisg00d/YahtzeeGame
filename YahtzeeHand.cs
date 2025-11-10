namespace Yahtzee
{
    public class YahtzeeHand
    {
        public int[] Dice { get; private set; }

        public YahtzeeHand(int[] dice)
        {
            ValidateInput(dice);
            Dice = dice;
        }

        private void ValidateInput(int[] dice)
        {
            if (dice.Length != 5)
            {
                throw new ArgumentException("Hand must contain exactly 5 dice");
            }

            foreach (int die in dice)
            {
                if (die < 1 || die > 6)
                {
                    throw new ArgumentException("Dice values must be between 1 and 6");
                }
            }
        }

        public string GetHandType()
        {
            // Group dice by their values and count occurrences
            var groups = Dice.GroupBy(d => d)
                           .Select(g => g.Count())
                           .OrderByDescending(count => count)
                           .ToList();

            // Determine hand type based on group patterns
            if (groups[0] == 5)
                return "Yahtzee";

            if (groups[0] == 4)
                return "Four of a kind";

            if (groups[0] == 3 && groups[1] == 2)
                return "Full house";

            if (groups[0] == 3)
                return "Three of a kind";

            if (groups[0] == 2 && groups[1] == 2)
                return "Two pair";

            if (groups[0] == 2)
                return "One pair";

            return "One of a kind";
        }
    }
}