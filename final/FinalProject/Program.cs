using System;

// TODO: 
// check the that the prints are good and understandable 
// Add comments and try and catch for parse.
class Program
{
    static void Main(string[] args)
    {
        // Initial variables.
        Account account = null;
        TransactionsManager transactionsManager = null;
        FileManager fileManager = new FileManager();
        Report report = new Report();
        
        // Possibility to load a file at the start.
        Console.WriteLine("Welcome to the the Money Tracker App!");
        Console.Write("\nDo you want to load a file? [y/n] ");
        string loadNewFile = Console.ReadLine();
        if (loadNewFile.Equals("y"))
        {
            account = new Account();
            transactionsManager = new TransactionsManager(account,report,fileManager);
            transactionsManager.LoadTransactionManager();

        } else
        {   
            // If not get account and categories info from the user.
            string continueNext = "n";
            while (continueNext.Equals("n"))
            {
                Console.Clear();
                Console.Write("\x1b[3J");
                // Account.
                Console.WriteLine("\nCreate your account! ");
                Console.Write("\nInsert username: ");
                string userName = Console.ReadLine();

                float balance = 0;
                try
                {
                    Console.Write("Insert balance in dollars: ");
                    balance = float.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Wrong value!");
                    Environment.Exit(1);
                }

                account = new Account(userName,balance);
                Console.WriteLine("════════════════════════════════════════");
                Console.Write("\nContinue? [y/n] ");
                continueNext = Console.ReadLine();
            }

            transactionsManager = new TransactionsManager(account,report,fileManager);

            string continueNext2 = "y";
            while (continueNext2.Equals("y"))
            {
                Console.Clear();
                Console.Write("\x1b[3J");
                // Categories.
                Console.WriteLine("\nAdd Categories! ");
                Console.WriteLine("\n[For income transactions a default category is already created]");
                transactionsManager.AddCatergory();
                Console.Write("\nAdd another one? [y/n] ");
                continueNext2 = Console.ReadLine();
            }
            
        }

        // Update Subscription transactions payments, if present.
        transactionsManager.UpdateBalanceFromSubscriptions();

        // Main menu.
        string userInput = "";
        while (!userInput.Equals("12"))
        {
            Console.Clear();
            Console.Write("\x1b[3J");
            Console.WriteLine("\n══════════════════ MENU ══════════════════");
            transactionsManager.PrintBalance();
            Console.WriteLine("\n1. Add a transaction.");
            Console.WriteLine("2. Remove a transaction.");
            Console.WriteLine("3. Show Transactions.");
            Console.WriteLine("4. Modify a Transaction.");
            Console.WriteLine("5. Add a category.");
            Console.WriteLine("6. Remove a category.");
            Console.WriteLine("7. Show Categories.");
            Console.WriteLine("8. Save in file.");
            Console.WriteLine("9. Load file.");
            Console.WriteLine("10. Check up coming bills.");
            Console.WriteLine("11. Show Report.");
            Console.WriteLine("12. Quit.");
            Console.Write("\nInsert options: ");
            userInput = Console.ReadLine();

            switch (userInput)
            {
                case "1":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.AddTransaction();
                        Program.continueUserPrompt();
                    } break;
                case "2":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.DeleteTransaction();
                        Program.continueUserPrompt();
                    } break;
                case "3":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.PrintTransactions();
                        Program.continueUserPrompt();
                    } break;
                case "4":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.ModifyTransaction();
                        Program.continueUserPrompt();
                    } break;
                case "5":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.AddCatergory();
                        Program.continueUserPrompt();
                    } break;
                case "6":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.DeleteCategory();
                        Program.continueUserPrompt();
                    } break;
                case "7":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.PrintCategories();
                        Program.continueUserPrompt();
                    } break;
                case "8":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.SaveTransactionsManager();
                        Program.continueUserPrompt();
                    } break;
                case "9":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.LoadTransactionManager();
                        Program.continueUserPrompt();
                    } break;
                case "10":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.ShowUpComingBills();
                        Program.continueUserPrompt();
                    } break;
                case "11":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        transactionsManager.PrintReport();
                        Program.continueUserPrompt();
                    } break;
            }
        }
    }

    // Utility function.
    private static void continueUserPrompt()
    {
        Console.Write("\nPress Enter to continue...");
        string proceed = Console.ReadLine();
    }
}