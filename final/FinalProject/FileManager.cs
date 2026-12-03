using System.Xml.Linq;

class FileManager
{
    private string _fileName;

    public FileManager() {}

    public void save(string name, float balance, List<Transaction> transactions, List<Category> categories)
    {
        
    }

    public void load(TransactionsManager transactionsManager)
    {
        
    }

    public void setFileName(string fileName)
    {
        _fileName = fileName;
    }
}