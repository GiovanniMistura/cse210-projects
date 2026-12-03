using System.Runtime.InteropServices;

class Transaction
{
    protected float _amount;
    protected string _description;

    public Transaction() {}

    public Transaction(float amount, string description)
    {
        _amount = amount;
        _description = description;
    }

    public virtual void print()
    {
        Console.WriteLine("Amount: ", _amount);
        Console.WriteLine("Description: ", _description);
    }

    public void setAmount(float amount)
    {
        _amount = amount;
    }

    public void setDescription(string description)
    {
        _description = description;
    }
}