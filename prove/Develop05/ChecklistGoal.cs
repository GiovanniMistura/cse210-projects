
class ChecklistGoal : Goal
{
    private int _timesToDo;
    private int _progress;
    private int _additionalPoints;

    public ChecklistGoal(string title, string desc, int timesToDo, int points, int addPoints) : base(title,desc,points)
    {
        _timesToDo = timesToDo;
        _additionalPoints = addPoints;
    }

    public ChecklistGoal(string title, string desc, int timesToDo, int points, int addPoints,int progress) : base(title,desc,points)
    {
        _timesToDo = timesToDo;
        _additionalPoints = addPoints;
        _progress = progress;
    }

    public override void Display()
    {
        if (_progress == _timesToDo)
        {
            Console.Write("{X} " + _title + " (" + _description + "). -- Currently completed "+_progress+"/"+_timesToDo+"\n");
        } else
        {
            Console.Write("{ } " + _title + " (" + _description + "). -- Currently completed "+_progress+"/"+_timesToDo+"\n");
        }       
    }

    public void UpdateProgess()
    {
        _progress += 1;
    }

    // Getters
    public int GetPoints()
    {
        if (_timesToDo == _progress)
        {
            return _points + _additionalPoints;
        }
        return _points;
    }

    public int GetTimesToDo()
    {
        return _timesToDo;
    }

    public int GetProgress()
    {
        return _progress;
    }

    public int GetAdditionalPoints()
    {
        return _additionalPoints;
    }
}