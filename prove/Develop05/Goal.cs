
class Goal
{
    protected string _title;
    protected string _description;
    protected int _points;

    public Goal(string title, string desc,int points)
    {
        _title = title;
        _description = desc;
        _points = points;
    }

    public virtual void Display()
    {
        Console.Write("{ } " + _title + " (" + _description + ").\n");
    }

    // Getters
    public string GetTitle()
    {
        return _title;
    }

    public string GetDescription()
    {
        return _description;
    }

    
}