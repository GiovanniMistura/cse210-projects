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
    }

    public void addTransaction()
    {
        //_transactions.Add(transaction);
    }

    public void deleteTransaction()
    {
        //_transactions.RemoveAt(index);
    }

    public void modifyTransaction()
    {
        
    }

    public void addCatergory()
    {
        //_categories.Add(category);
    }

    public void deleteCategory()
    {
        //_categories.RemoveAt(index);
    }

    public void showUpComingBills()
    {
        
    }

    public void saveTransactionsManager()
    {
        
    }

    public void loadTransactionManager()
    {
        
    }

    public void printTransactions()
    {
        
    }

    public void printCategories()
    {
        
    }

    public void printBalance()
    {
        
    }

}