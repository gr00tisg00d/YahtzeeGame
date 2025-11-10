// Player information class

namespace Yahtzee
{
    public class Player
    {
        private string _name;
        private string? userInput;

        public Player(string name)
        {
            this._name = name;
            this.userInput = null;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string? UserInput
        {
            get { return userInput; }
            set { userInput = value; }
        }

        public string? GetUserSelection()
        {
            return userInput = Console.ReadLine();
        }
    }
}
