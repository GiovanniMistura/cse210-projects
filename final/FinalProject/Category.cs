using System.Text.Json.Serialization;

class Category
{
    private string _name;
    private float _spendingLimit;

    private float _totalSpeding;

    // Getters.
    public string name => _name;
    public float spendingLimit => _spendingLimit;
    public float totalSpeding => _totalSpeding;

    public Category() {}

    public Category(string name, float spendingLimit)
    {
        _name = name;
        _spendingLimit = spendingLimit;
    }

    [JsonConstructor]
    public Category(string name, float spendingLimit, float totalSpeding)
    {
        _name = name;
        _spendingLimit = spendingLimit;
        _totalSpeding = totalSpeding;
    }

    public void Print()
    {
        Console.WriteLine("Name: " + _name);
        Console.WriteLine("Spending limit: " + _spendingLimit);
    }


    // Comparison functions override.
    public override bool Equals(object obj)
    {
        if (obj is not Category category)
            return false;

        return _name == category._name &&
            _spendingLimit == category._spendingLimit;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_name, _spendingLimit);
    }

    // Setters.
    public void SetTotalSpeding(float totalSpeding)
    {
         _totalSpeding = totalSpeding;
    }
}