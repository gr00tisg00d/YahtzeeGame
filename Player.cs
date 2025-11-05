// Player information class

using System.Dynamic;

public class Player
{

    private string _name;
    private string userInput;

    public Player(string Name)
    {
        this._name = Name;
        this.userInput = userInput;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public string UserInput
    {
        get { return userInput; }
        set { userInput = value; }
    }

    public string GetUserSelection()
    {
        return userInput = Console.ReadLine();
    }

}
