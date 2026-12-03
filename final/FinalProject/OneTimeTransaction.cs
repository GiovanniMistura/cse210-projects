class OneTimeTransaction : Transaction
{
    private Category _category;
     
    public OneTimeTransaction() {}

    public OneTimeTransaction(float amount, string description, Category category) : base(amount,description)
    {
        _category = category;
    }

    public override void print()
    {
        Console.WriteLine("Amount: ", _amount);
        Console.WriteLine("Description: ", _description);
        Console.WriteLine("Category: ", _category.getName());
    }
}