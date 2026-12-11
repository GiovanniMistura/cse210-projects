using System.Text.Json.Serialization;

class OneTimeTransaction : Transaction
{
    public OneTimeTransaction() {}

    [JsonConstructor]
    public OneTimeTransaction(float amount, string description, string categoryName) : base(amount,description,categoryName)
    {
        
    }

    
}