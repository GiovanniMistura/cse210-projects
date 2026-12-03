class SubscriptionTransaction : Transaction
{
    private DateOnly _startDate;
    private float _monthlyRecurrence;
    private Category _category;

    private float totSpendingSoFar;

    public SubscriptionTransaction() {}

    public SubscriptionTransaction(float amount, string description, DateOnly startDate, float monthlyRecurrence, 
        Category category) : base(amount,description)
    {
        _startDate = startDate;
        _monthlyRecurrence = monthlyRecurrence;
        _category = category;
        totSpendingSoFar = 0;

    }

    public override void print()
    {
        Console.WriteLine("Amount: ", _amount);
        Console.WriteLine("Description: ", _description);
        Console.WriteLine("Category: ", _category.getName());  
        Console.WriteLine("Start date: ", _startDate.ToString());
        Console.WriteLine("Recurrence: " + _monthlyRecurrence);     
    }

    public DateOnly nextBilling()
    {
        DateOnly todayDate = new DateOnly();
        return todayDate; 
    }

    // Getters and setters.
    public DateOnly getStartDate()
    {
        return _startDate;
    }

    public void setStartDate(DateOnly startDate)
    {
        _startDate = startDate;
    }

    public float getMonthlyRecurrence()
    {
        return _monthlyRecurrence;
    }

    public void setMonthlyRecurrence(float monthlyRecurrence)
    {
        _monthlyRecurrence = monthlyRecurrence;
    }


}