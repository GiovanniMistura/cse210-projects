using System.Text.Json.Serialization;

class SubscriptionTransaction : Transaction
{
    private DateOnly _startDate;
    private int _recurrence;
    private DateOnly _lastBillDate;

    // Getters.
    public DateOnly startDate => _startDate;
    public int recurrence => _recurrence;

    public DateOnly lastBillDate => _lastBillDate;

    public SubscriptionTransaction() {}

    public SubscriptionTransaction(float amount, string description, DateOnly startDate, int recurrence, 
        string categoryName) : base(amount,description,categoryName)
    {
        _startDate = startDate;
        _recurrence = recurrence;

    }

    [JsonConstructor]
    public SubscriptionTransaction(float amount, string description, DateOnly startDate, int recurrence, 
        string categoryName, DateOnly lastBillDate) : base(amount,description,categoryName)
    {
        _startDate = startDate;
        _recurrence = recurrence;
        _lastBillDate = lastBillDate;

    }

    public override void Print()
    {
        Console.WriteLine("Amount: " + _amount);
        Console.WriteLine("Description: " + _description);
        Console.WriteLine("Category: " + _categoryName);  
        Console.WriteLine("Start date: " + _startDate.ToString());
        Console.WriteLine("Recurrence: " + _recurrence);     
    }

    // Returns the next billing date from today.
    public DateOnly NextBilling()
    {
 
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        DateOnly nextDate = _startDate;
        int occurrence = 0;
        // Update next date with the new billing date until is lower than today.
        while (nextDate <= today)
        {
            occurrence++;
            nextDate = _startDate.AddMonths(occurrence * _recurrence);
        }

        return nextDate; 
    }

    // Setters.

    public void SetStartDate(DateOnly startDate)
    {
        _startDate = startDate;
    }

    public void SetRecurrence(int recurrence)
    {
        _recurrence = recurrence;
    }

    public void SetLastBillDate(DateOnly lastBillDate)
    {
        _lastBillDate = lastBillDate;
    }


}