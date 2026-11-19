using System;

class Program
{
    static void Main(string[] args)
    {
        GoalsManager goalsManager = new GoalsManager();

        string input = "";
        while (input != "0")
        {
            goalsManager.DisplayTotPoints();

            Console.WriteLine("\nMenu options: ");
            Console.WriteLine("\t1. Create a New Goal");
            Console.WriteLine("\t2. List Goals");
            Console.WriteLine("\t3. Save Goals");
            Console.WriteLine("\t4. Load Goals");
            Console.WriteLine("\t5. Record Event");
            Console.WriteLine("\t6. Delete completed goals");
            Console.WriteLine("\t0. Quit");
            
            Console.Write("Select a choice from the menu: ");
            input = Console.ReadLine();

            switch(input)
            {
                case "1":
                    {
                        goalsManager.AddGoal();
                    } break;
                case "2":
                    {
                        goalsManager.DisplayGoals();
                    } break;
                case "3":
                    {
                        goalsManager.SaveToFile();
                    } break;
                case "4":
                    {
                        goalsManager.LoadFile();
                    } break;
                case "5":
                    {
                        goalsManager.UpdateGoal();
                    } break;
                case "6":
                    {
                        goalsManager.DeleteCompletedGoals();
                    } break;
            }
        }
    }
}