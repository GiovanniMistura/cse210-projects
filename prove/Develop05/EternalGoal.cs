
class EternalGoal : Goal
{
    public EternalGoal(string title, string desc, int points) : base(title,desc,points)
    {
        
    }

    public int GetPoints()
    {
        return _points;
    }
}