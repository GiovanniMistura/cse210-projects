class Report
{
    public Report() {}

    // Given the list of transactions and categories, prints each category
    // and the corrisponding spending in percentage to its limit.
    public void PrintReport(List<Transaction> transactions, List<Category> categories)
    {
        const int maxBarLength = 30;

        Console.WriteLine("Spending by Category");
        Console.WriteLine("\n");

        // Compute the percentages to be shown in the bar and prints it.
        // The percentages are rounded to int.
        foreach (Category category in categories)
        {
            float percentage = 0;
            string status = "";
            if (category.name.Equals("Income"))
            {
                percentage = category.totalSpeding;
            }
            else
            {
                percentage = category.spendingLimit == 0
                ? 0
                : category.totalSpeding / category.spendingLimit;

                status = category.totalSpeding > category.spendingLimit
                ? "OVER LIMIT"
                : "";
            }

            int barLength = (int)(Math.Min(percentage, 1) * maxBarLength);
            string bar = new string('#', barLength);
            string empty = new string('-', maxBarLength - barLength);


            Console.WriteLine(
                $"{category.name,-15} |{bar}{empty}| " +
                $"{category.totalSpeding,8:C} / {category.spendingLimit:C} {status}");
        }
    }

}