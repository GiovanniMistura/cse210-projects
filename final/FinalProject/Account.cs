using System.Text.Json.Serialization;

class Account
{
    private string _userName;
    private float _moneyBalance;

    // Getters.
    public string userName => _userName;
    public float moneyBalance => _moneyBalance;

    public Account() {}

    [JsonConstructor]
    public Account(string userName, float moneyBalance)
    {
        _userName = userName;
        _moneyBalance = moneyBalance;
    }

    // Print functions.
    public void ShowBalance()
    {
        Console.WriteLine("Balance: " + _moneyBalance);
    }

    public void PrintUserName()
    {
        Console.WriteLine("Username: " + _userName);
    }
    
    // Balance management functions.
    public void AddBalance(float value)
    {
        _moneyBalance += value;
    }

    public void SubBalance(float value)
    {
        _moneyBalance -= value;
    }
}