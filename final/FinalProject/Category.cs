class Category
{
    private string _name;
    private float _spendingLimit;

    public Category() {}

    public Category(string name, float spendingLimit)
    {
        _name = name;
        _spendingLimit = spendingLimit;
    }

    public void print()
    {
        Console.WriteLine();
    }

    public string getName()
    {
        return _name;
    }

    public float getSpendingLimit()
    {
        return _spendingLimit;
    }
}