class Account
{
    private string _userName;
    private float _moneyBalance;

    public Account() {}

    public Account(string userName, float moneyBalance)
    {
        _userName = userName;
        _moneyBalance = moneyBalance;
    }

    public void showBalance()
    {
        Console.WriteLine("Balance: " + _moneyBalance);
    }

    public void printUserName()
    {
        Console.WriteLine("Username: " + _userName);
    }

    public void addBalance(float value)
    {
        _moneyBalance += value;
    }

    public void subBalance(float value)
    {
        _moneyBalance -= value;
    }
}