
class SimpleGoal : Goal
{
    private bool _completed = false;

    public SimpleGoal(string title, string desc,int points) : base(title,desc,points)
    {
        
    }

    public SimpleGoal(string title, string desc,int points,bool completed) : base(title,desc,points)
    {
        _completed = completed;
    }

    public override void Display()
    {
        if (_completed)
        {
            Console.Write("{X} " + _title + " (" + _description + ").\n");
        } else
        {
            Console.Write("{ } " + _title + " (" + _description + ").\n");
        }
    }

    public void completeGoal()
    {
        _completed = true;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Getters
    public bool GetCompleted()
    {
        return _completed;
    }
}