using System.Text.Json;

class FileManager
{
    private string _fileName;


    public FileManager() {}

    // Save Account and the transactions and categories list in a json file.
    public void Save(Account account, List<Transaction> transactions, List<Category> categories)
    {
        // Get the name and make sure it is a json file, if not
        // force the .json extension.
        Console.Write("What is the name of the json file? ");
        _fileName = Console.ReadLine();
        if (!_fileName.Contains(".json"))
        {
            Console.WriteLine("\nFile extension not inseted or incorrect.");
            string[] nameFile = _fileName.Split(".");
            _fileName = nameFile[0] + ".json";
            Console.WriteLine("Changed to json, new file name: " + _fileName);
        }

        // If the file do not exits it is created
        if (!File.Exists(_fileName))
        {
            FileStream file = File.Create(_fileName);
            file.Close();
        } 

        // using json serializer create the json file
        try
        {
            object data = new
            {
                Transactions = transactions,
                Categories = categories,
                Account = account
            };

            string json = JsonSerializer.Serialize(
                data,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(_fileName, json);

        }
        catch (IOException)
        {
            Console.WriteLine("The file could not be written");
        }
    }

    // Load a transactionsManager an Account and the list of transactions and categories contained in a json file.
    public void Load(TransactionsManager transactionsManager)
    {
        Console.Write("What is the name of the json file? ");
        string _fileName = Console.ReadLine();

        try
        {
            string json = File.ReadAllText(_fileName);

            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            List<Transaction> loadedTransactions = root.GetProperty("Transactions")
                .Deserialize<List<Transaction>>() ?? new List<Transaction>();
            
            transactionsManager.SetTransactions(loadedTransactions);

            List<Category> loadedCategories =root.GetProperty("Categories")
                .Deserialize<List<Category>>() ?? new List<Category>();

            transactionsManager.SetCategories(loadedCategories);

            Account loadedAccount = root.GetProperty("Account")
                .Deserialize<Account>() ?? new Account();

            transactionsManager.SetAccount(loadedAccount);

        }
        catch (IOException)
        {
            Console.WriteLine("The file could not be read:");
            //Environment.Exit(1);
        }
    }

    // Setters.
    public void SetFileName(string fileName)
    {
        _fileName = fileName;
    }
}