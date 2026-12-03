using System;

class Program
{
    static void Main(string[] args)
    {
        Account account = null;
        TransactionsManager transactionsManager = null;
        FileManager fileManager = new FileManager();
        Report report = new Report();
        
        Console.WriteLine("Welcome to the the Money Tracker App!");
        Console.Write("\nDo you want to load a file? [y/n] ");
        string loadNewFile = Console.ReadLine();
        if (loadNewFile.Equals("y"))
        {
            Console.Write("Insert the file name: ");
            fileManager.setFileName(Console.ReadLine());
            account = new Account();
            transactionsManager = new TransactionsManager(account,report,fileManager);
            transactionsManager.loadTransactionManager();

        } else
        {
            string continueNext = "n";
            while (continueNext.Equals("n"))
            {
                Console.Clear();
                Console.WriteLine("\nCreate your account! ");
                Console.Write("\nInsert username:  ");
                string userName = Console.ReadLine();

                Console.Write("Insert balance:  ");
                float balance = float.Parse(Console.ReadLine());

                account = new Account(userName,balance);
                Console.WriteLine("\n --- . --- . --- . --- . --- . --- . --- . --- . ---");
                Console.WriteLine("Account recap: ");
                account.printUserName();
                account.showBalance(); 
                Console.WriteLine("\n --- . --- . --- . --- . --- . --- . --- . --- . ---");
                Console.Write("\nContinue? [n/y]");
                continueNext = Console.ReadLine();
            }

            transactionsManager = new TransactionsManager(account,report,fileManager);
            
        }
       

        string userInput = "";
        while (!userInput.Equals("10"))
        {
            Console.Clear();
            Console.WriteLine("\n1. Add a transaction.");
            Console.WriteLine("2. Remove a transaction.");
            Console.WriteLine("3. Add a category.");
            Console.WriteLine("4. Remove a category.");
            Console.WriteLine("5. Save in file.");
            Console.WriteLine("6. Load file.");
            Console.WriteLine("7. Check up coming bills.");
            Console.WriteLine("8. Show Transactions.");
            Console.WriteLine("9. Show Category Report.");
            Console.WriteLine("10. Quit.");
            Console.Write("\nInsert options: ");
            userInput = Console.ReadLine();

            switch (userInput)
            {
                case "1":
                    {
                        transactionsManager.addTransaction();
                    } break;
                case "2":
                    {
                        transactionsManager.deleteTransaction();
                    } break;
                case "3":
                    {
                        transactionsManager.addCatergory();
                    } break;
                case "4":
                    {
                        transactionsManager.deleteCategory();
                    } break;
                case "5":
                    {
                        transactionsManager.saveTransactionsManager();
                    } break;
                case "6":
                    {
                        transactionsManager.loadTransactionManager();
                    } break;
                case "7":
                    {
                        transactionsManager.showUpComingBills();
                    } break;
                case "8":
                    {
                        transactionsManager.printTransactions();
                    } break;
                case "9":
                    {
                        transactionsManager.printCategories();
                    } break;
            }
        }
    }
}