using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(IncomeTransaction), "income")]
[JsonDerivedType(typeof(OneTimeTransaction), "oneTime")]
[JsonDerivedType(typeof(SubscriptionTransaction), "subscription")]
class Transaction
{
    protected float _amount;
    protected string _description;

    protected string _categoryName;

    // Getter.
    public float amount => _amount;
    public string description => _description;
    public string categoryName => _categoryName;
    public Transaction() {}

    [JsonConstructor]
    public Transaction(float amount, string description,string categoryName)
    {
        _amount = amount;
        _description = description;
        _categoryName = categoryName;
    }

    public virtual void Print()
    {
        Console.WriteLine("Amount: " + _amount);
        Console.WriteLine("Description: " + _description);
        Console.WriteLine("Category: " + _categoryName);
    }

    // Setters.
    public void SetAmount(float amount)
    {
        _amount = amount;
    }

    public void SetDescription(string description)
    {
        _description = description;
    }

    public void SetCategoryName(string categoryName)
    {
        _categoryName = categoryName;
    }
}