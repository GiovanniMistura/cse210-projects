using System.Text.Json.Serialization;

class IncomeTransaction : Transaction
{
    public IncomeTransaction() {}

    [JsonConstructor]
    public IncomeTransaction(float amount, string description,string categoryName) : base(amount,description,categoryName)
    {
        
    }
}