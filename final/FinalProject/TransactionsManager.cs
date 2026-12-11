using System.Data.Common;

class TransactionsManager
{
    
    private Account _account;
    private Report _report;
    private FileManager _fileManger;
    private List<Transaction> _transactions;
    private List<Category> _categories;

    public TransactionsManager() {}

    public TransactionsManager(Account account, Report report, FileManager fileManager)
    {
        _account = account;
        _report = report;
        _fileManger = fileManager;
        _transactions = new List<Transaction>();
        _categories = new List<Category>();
        AddDefaultCategories();
    }

    // Initial set up function.
    private void AddDefaultCategories()
    {
        _categories.Add(new Category("Income",0));
    }

    // Add a transaction and updates the balance.
    public void AddTransaction()
    {
        // Get the transaction type.
        string transactionType = "";
        while (!transactionType.Equals("1") && !transactionType.Equals("2") && !transactionType.Equals("3"))
        {
            Console.WriteLine("\nType of transacitions: ");
            Console.WriteLine("1. One time Transaction (paid once).");
            Console.WriteLine("2. Subscription Transaction.");
            Console.WriteLine("3. Income Transaction.");
            Console.Write("\nWhat type of transaction do you want to add: ");
            transactionType = Console.ReadLine();
        }

        // Get the values for the transaction and add it to _transactions.
        float amount = 0;
        try
        {
            Console.Write("\nInsert the amount in dollars: ");
            amount = float.Parse(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Wrong value!");
            Environment.Exit(1);
        }

        Console.Write("Insert the description: ");
        string description = Console.ReadLine();

        if (transactionType.Equals("1"))
        {
            Category category = ChooseCategory();
            UpdateCategorySpending(category.name,amount);
            _transactions.Add(new OneTimeTransaction(amount,description,category.name));
            _account.SubBalance(amount);
        } 
        else if (transactionType.Equals("2"))
        {    
            Category category = ChooseCategory();
            UpdateCategorySpending(category.name,amount);
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            Console.WriteLine("Starting date: " + today);

            int recurrence = 0;
            try
            {
                Console.Write("Insert the monthly recurrence: [1 for once, 2 twice etc.] ");
                recurrence = Int32.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Wrong value!");
                Environment.Exit(1);
            }

            _transactions.Add(new SubscriptionTransaction(amount,description,today,recurrence,category.name,today)); 
            _account.SubBalance(amount);
        
        } 
        else if (transactionType.Equals("3"))
        {
            Category category = _categories.Find(cat => cat.name.Equals("Income"));
            UpdateCategorySpending(category.name,amount);
            _transactions.Add(new IncomeTransaction(amount,description,category.name));
            _account.AddBalance(amount);
        }

        Console.WriteLine("\nTransaction added.");
        PrintBalance();
    }

    // Delete a transaction and updates the balance.
    public void DeleteTransaction()
    {
        PrintTransactions();
        int indexToDelete = 0;
        try
        {
            Console.Write("\nWhich transaction do you want to remove? [insert the number] ");
            indexToDelete = Int32.Parse(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Wrong value!");
            Environment.Exit(1);
        }

        // Before deleting a transaction, update the balance.
        Transaction transaction = _transactions[indexToDelete];
        if (transaction is OneTimeTransaction)
        {
            _account.AddBalance(transaction.amount);
        } 
        else if (transaction is IncomeTransaction)
        {

            _account.SubBalance(transaction.amount);
        }
        _transactions.RemoveAt(indexToDelete);
        Console.WriteLine("Transaction n. " + indexToDelete + " removed.");
    }

    // Modify a transaction and updates the balance.
    public void ModifyTransaction()
    {
        PrintTransactions();
        // Get the transaction to modify.
        int indexToModify = 0;
        try
        {
            Console.Write("\nWhich transaction do you want to modify? [insert the number] ");
            indexToModify = Int32.Parse(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Wrong value!");
            Environment.Exit(1);
        }
        Transaction transactionToModify = _transactions[indexToModify];
        // Start the to modify it, based on the transaction type.
        Console.Clear();
        Console.Write("\x1b[3J");
        Console.WriteLine("Transaction chosen: ");
        _transactions[indexToModify].Print();
        // Undo the spending of the transaction in the category.
        UpdateCategorySpending(transactionToModify.categoryName,transactionToModify.amount,false);

        float amount = 0;
        try
        {
            Console.Write("\nInsert the new amount in dollars: ");
            amount = float.Parse(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Wrong value!");
            Environment.Exit(1);
        }

        Console.Write("Insert the new description: ");
        string description = Console.ReadLine();
        transactionToModify.SetDescription(description);

        if (transactionToModify is OneTimeTransaction oneTimeTransaction)
        {
            Category category = ChooseCategory();
            oneTimeTransaction.SetCategoryName(category.name);
            _account.AddBalance(transactionToModify.amount);
            _account.SubBalance(amount);
            
        } 
        else if (transactionToModify is SubscriptionTransaction subscriptionTransaction)
        {
            Category category = ChooseCategory();
            subscriptionTransaction.SetCategoryName(category.name);

            int recurrence = 0;
            try
            {
                Console.Write("Insert the monthly recurrence: [1 for once a month, 2 for every two months etc] ");
                recurrence = Int32.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Wrong value!");
                Environment.Exit(1);
            }
            subscriptionTransaction.SetRecurrence(recurrence);
        }
        else if (transactionToModify is IncomeTransaction incomeTransaction)
        {
             _account.SubBalance(transactionToModify.amount);
            _account.AddBalance(amount);
        }
        // The new amount of the transaction is modified here to be able
        // to use the old value.
        transactionToModify.SetAmount(amount);

        // Update the total spending of the category.
        UpdateCategorySpending(transactionToModify.categoryName,amount);

        Console.Clear();
        Console.Write("\x1b[3J");
        Console.WriteLine("Transaction modified: ");
        _transactions[indexToModify].Print();
    }

    // Add a category.
    public void AddCatergory()
    {
        Console.Write("\nInsert category name: ");
        string catName = Console.ReadLine();

        float spendingLimit = 0;
        try
        {
            Console.Write("Insert spending limit: ");
            spendingLimit = float.Parse(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Wrong value!");
            Environment.Exit(1);
        }

        Category category = new Category(catName,spendingLimit);
        _categories.Add(category);
    }

    // Delete a category.
    public void DeleteCategory()
    {
        PrintCategories();
        int indexToDelete = -1;
        try
        {
            while (indexToDelete < 0 && indexToDelete > (_categories.Count()-1))
            {
                Console.Write("\nWhich category do you want to remove? [insert the number] ");
                indexToDelete = Int32.Parse(Console.ReadLine());
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Wrong value!");
            Environment.Exit(1);
        }

        // Checke that the Category is not used in a transaction.
        // If it is, it cannot be deleted.
        Category categoryToDelete = _categories[indexToDelete];
        List<Transaction> matchTransactions = _transactions.Where(item => (item is OneTimeTransaction oneTimeTransaction && oneTimeTransaction.categoryName.Equals(categoryToDelete)) 
            || (item is SubscriptionTransaction subscriptionTransaction  && subscriptionTransaction.categoryName.Equals(categoryToDelete.name))).ToList();
        if (matchTransactions.Count() > 0)
        {
            Console.WriteLine("Impossible remove category because present in the following transactions: ");
            foreach (Transaction transaction in matchTransactions)
            {
                transaction.Print();
                Console.WriteLine("════════════════════════════════════════");
            }
        }
        else
        {
            _categories.RemoveAt(indexToDelete);
            Console.WriteLine("Category n. " + indexToDelete + " removed.");
        }
    }

    // Prints all the upcoming bills of the month, meaning the subscription transaction.
    public void ShowUpComingBills()
    {
        Console.WriteLine("\nUpcoming bills of this month: ");
        int count = 0;
        foreach (Transaction transaction in _transactions)
        {
            if (transaction is SubscriptionTransaction subscriptionTransaction)
            {
                Console.WriteLine("\nDescription: " + subscriptionTransaction.description);
                Console.WriteLine("Amount: " + subscriptionTransaction.amount);
                Console.WriteLine("Billing date: " + subscriptionTransaction.NextBilling().ToString());
                Console.WriteLine("════════════════════════════════════════");
                count++;
            }
        }
        if (count == 0)
        {
            Console.WriteLine("No upcoming bills, Yay!");
        }

    }

    // Save the data of the transaction manager to a json file.
    public void SaveTransactionsManager()
    {
        _fileManger.Save(_account,_transactions,_categories);
    }

    // Load the data of a transaction manager from a json file.
    public void LoadTransactionManager()
    {
        _fileManger.Load(this);
    }

    // Prints all the transactions.
    public void PrintTransactions()
    {
        int index = 0;
        Console.WriteLine("\n");
        foreach (Transaction transaction in _transactions)
        {
            Console.WriteLine(index + ".");
            transaction.Print();
            Console.WriteLine("════════════════════════════════════════\n");
            index++;
        }
    }

    // Prints all the categories.
    public void PrintCategories()
    {
        int index = 0;
        foreach (Category cat in _categories)
        {
            Console.WriteLine(index + ". ");
            cat.Print();
            Console.WriteLine("════════════════════════════════════════\n");
            index++;
        }
    }

    // Print the balance.
    public void PrintBalance()
    {
        _account.ShowBalance();
    }

    // Prints the report.
    public void PrintReport()
    {
        _report.PrintReport(_transactions,_categories);
    }

    // Update Subscriptions lastBillDate and add the bills paid up to today.
    public void UpdateBalanceFromSubscriptions()
    {
        foreach (Transaction transaction in _transactions)
        {
            if (transaction is SubscriptionTransaction subscriptionTransaction)
            {
                
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                float amountPaid = 0;
                int occurrence = 1;
                DateOnly nextDate = subscriptionTransaction.lastBillDate.AddMonths(occurrence * subscriptionTransaction.recurrence);;
                // For each new billing date the subscription bill is added
                // unitl it surpasses today, it is also added to the category total spending
                // and the account balance.
                while (nextDate <= today)
                {
                    amountPaid += subscriptionTransaction.amount;
                    subscriptionTransaction.SetLastBillDate(nextDate);  
                    occurrence++;
                    nextDate = today.AddMonths(occurrence * subscriptionTransaction.recurrence);
                }
                UpdateCategorySpending(subscriptionTransaction.categoryName,amountPaid);
                _account.SubBalance(amountPaid);
            }
        }
    }
    // Setters.
    public void SetTransactions(List<Transaction> transactions)
    {
        _transactions = transactions;
    }

    public void SetCategories(List<Category> categories)
    {
        _categories = categories;
    }

    public void SetAccount(Account account)
    {
        _account = account;
    }

    // Utility function to get the category from the user.
    private Category ChooseCategory()
    {
        Category category = null;
        if (_categories.Count() <= 0)
        {
            Console.WriteLine("No Categories added yet. Please add a Category");
        }
        else
        {
            int catIndex = -1;
            while (catIndex < 0 || catIndex > (_categories.Count() - 1))
            {
                Console.WriteLine("\nCategories: ");
                PrintCategories();

                try
                {
                    Console.Write("Insert category by index: [0 or 1 etc.] ");
                    catIndex = Int32.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Wrong value!");
                    Environment.Exit(1);
                }
            }
            category = _categories[catIndex];

        }

        return category;
    }

    // Utility function to get update the categories total spending.
    private void UpdateCategorySpending(string categoryName, float amount, bool add = true)
    {
        foreach (Category category in _categories)
        {
            if (category.name.Equals(categoryName))
            {
                float oldTotal = category.totalSpeding;
                if (add)
                {
                    category.SetTotalSpeding(oldTotal + amount);
                }
                else
                {
                    category.SetTotalSpeding(oldTotal - amount);
                }
            }
        }
    }

}