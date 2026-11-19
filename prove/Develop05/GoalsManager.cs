
using System.Runtime.InteropServices;

class GoalsManager
{
    private string _fileName;
    private List<Goal> _goalList = new List<Goal>();
    private int _totPoints;

    public GoalsManager() {}

    public void SaveToFile()
    {
        Console.Write("What is the name of the file? ");
        _fileName = Console.ReadLine();

        // If the file do not exits it is created
        if (!File.Exists(_fileName))
        {
            FileStream file = File.Create(_fileName);
            file.Close();
        } 

        try
        {
            // Each line of the file contain an entry
            // and the attribute are separated by ~
            using (StreamWriter sw = new StreamWriter(_fileName))
            {
                sw.WriteLine(_totPoints);
                foreach (Goal goal in _goalList)
                {
                    if (goal is SimpleGoal)
                    {
                        SimpleGoal simpleGoal = (SimpleGoal)goal;
                        sw.WriteLine(simpleGoal.GetTitle()  + "~" + simpleGoal.GetDescription() + "~" + simpleGoal.GetPoints() + "~" + simpleGoal.GetCompleted());
                        
                    } else if (goal is EternalGoal)
                    {
                        EternalGoal eternalGoal = (EternalGoal)goal;
                        sw.WriteLine(eternalGoal.GetTitle()  + "~" + eternalGoal.GetDescription() + "~" + eternalGoal.GetPoints());
                        
                    } else if (goal is ChecklistGoal)
                    {
                        ChecklistGoal checklistGoal = (ChecklistGoal)goal;
                        sw.WriteLine(checklistGoal.GetTitle()  + "~" + checklistGoal.GetDescription() + "~" +  checklistGoal.GetTimesToDo() + "~" + 
                            checklistGoal.GetPoints() + "~" + checklistGoal.GetAdditionalPoints() + "~" + checklistGoal.GetProgress());
                    }  
                }
            }

                
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be written");
        }
    }

    public void LoadFile()
    {
        Console.Write("What is the name of the file? ");
        string _fileName = Console.ReadLine();

         try
        {
            // Open the text file using a stream reader.
            using (StreamReader reader = new(_fileName))
            {
                String line;
                _goalList.Clear();
                // read each line until line is null
                while ((line = reader.ReadLine()) != null)
                {
                    // gets the attributes, each separated by ~
                   string[] stringGoal = line.Split("~");
                   Goal goal = null;
                    if (stringGoal.Count() == 1)
                    {
                        _totPoints = Int32.Parse(stringGoal[0]);
                    }
                    else if (stringGoal.Count() == 3)
                    {
                        goal = new EternalGoal(stringGoal[0],stringGoal[1],Int32.Parse(stringGoal[2]));
                    } else if (stringGoal.Count() == 4)
                    {
                        goal = new SimpleGoal(stringGoal[0],stringGoal[1],Int32.Parse(stringGoal[2]),Boolean.Parse(stringGoal[3]));
                    } else if (stringGoal.Count() == 6)
                    {
                        goal = new ChecklistGoal(stringGoal[0],stringGoal[1],Int32.Parse(stringGoal[2]),Int32.Parse(stringGoal[3]),Int32.Parse(stringGoal[4]),
                            Int32.Parse(stringGoal[5]));
                    }
                    if (stringGoal.Count() != 1)
                    {
                        _goalList.Add(goal);
                    }

                }
            }
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
            Environment.Exit(1);
        }
    }

    public void AddGoal()
    {
        Console.WriteLine("\nThe type of goals are: ");
        Console.WriteLine("\t1. Simple Goald");
        Console.WriteLine("\t2. Eternal Goal");
        Console.WriteLine("\t3. Checklist Goald");
        Console.Write("Which type of goal would you like to create? ");
        string typeGoal = Console.ReadLine();

        if (!typeGoal.Equals("1") && !typeGoal.Equals("2") && !typeGoal.Equals("3"))
        {
            Console.WriteLine("Wrong input");
        } else
        {
            // Title
            Console.Write("What is the title of the goal? ");
            string title = Console.ReadLine();

            // Description
            Console.Write("Insert a short description of the goal? ");
            string desc = Console.ReadLine();

            // Points
            Console.Write("What is the amount of points associated with this goal? ");
            int points = Int32.Parse(Console.ReadLine());

            Goal newGoal = null;

            // Because of the check on the input I am sure that if we arrive here the input 
            // is either 1,2, or 3
            if (typeGoal.Equals("1"))
            {
                newGoal = new SimpleGoal(title,desc,points);
            } else if (typeGoal.Equals("2"))
            {
                newGoal = new EternalGoal(title,desc,points);
            } else if (typeGoal.Equals("3"))
            {
                Console.Write("How many times does this goal need to be completed for bonus? ");
                int timesToDo = Int32.Parse(Console.ReadLine());

                Console.Write("What is the bonus to accomplish it many times? ");
                int additionalPoints = Int32.Parse(Console.ReadLine());

                newGoal = new ChecklistGoal(title,desc,timesToDo,points,additionalPoints);
            }

            _goalList.Add(newGoal);
        }
    }

    public void DisplayGoals()
    {
        Console.WriteLine("\nThe goals are: ");
        for (int i = 0; i < _goalList.Count(); i++)
        {
            Console.Write((i+1) + ". ");
            _goalList[i].Display();
        }
    }

    public void DisplayTotPoints()
    {
        Console.WriteLine("\nYou have " + _totPoints + " points");
    }

    public void UpdateGoal()
    {
        DisplayGoals();
        Console.Write("\nWhich goal did you accomplish? ");
        int goalToUpDate = Int32.Parse(Console.ReadLine());       

        if (_goalList.Count() < 0)
        {
            Console.WriteLine("There are no goals present!");
        } else if (1 <= goalToUpDate && goalToUpDate <= _goalList.Count())
        {
             
            if (_goalList[goalToUpDate-1] is SimpleGoal)
            {
                SimpleGoal simpleGoal = (SimpleGoal)_goalList[goalToUpDate-1];
               
                if (!simpleGoal.GetCompleted())
                {
                    simpleGoal.completeGoal();
                    _totPoints += simpleGoal.GetPoints();
                } else
                {
                    Console.WriteLine("Goal already completed");
                }
                
            } else if (_goalList[goalToUpDate-1] is EternalGoal)
            {
                EternalGoal eternalGoal = (EternalGoal)_goalList[goalToUpDate-1];
                _totPoints += eternalGoal.GetPoints();
            } else if (_goalList[goalToUpDate-1] is ChecklistGoal)
            {
                ChecklistGoal checklistGoal = (ChecklistGoal)_goalList[goalToUpDate-1];
                
                if (checklistGoal.GetProgress() != checklistGoal.GetTimesToDo())
                {
                    checklistGoal.UpdateProgess();
                    _totPoints += checklistGoal.GetPoints();
                } else
                {
                    Console.WriteLine("Goal already completed");
                }
            }
        } else
        {
            Console.WriteLine("Wrong Input!");
        }
    }

    public void DeleteCompletedGoals()
    {
        int counter = 0;
        List<Goal> goalsToDelete = new List<Goal>();
        foreach (Goal goal in _goalList)
        {
            if (goal is SimpleGoal)
            {
                SimpleGoal simpleGoal = (SimpleGoal)goal;
                if (simpleGoal.GetCompleted())
                {
                    goalsToDelete.Add(goal);
                    counter++;
                }
                        
            } else if (goal is ChecklistGoal)
            {
                ChecklistGoal checklistGoal = (ChecklistGoal)goal;
                if (checklistGoal.GetProgress() == checklistGoal.GetTimesToDo())
                {
                    goalsToDelete.Add(goal);
                    counter++;
                }      
            }  
        }
        _goalList.RemoveAll( item => goalsToDelete.Contains(item));
        Console.WriteLine(counter + " goals have been deleted.");
    }
}