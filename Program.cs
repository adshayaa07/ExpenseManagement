using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

class Transaction
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; }
    public DateTime Date { get; set; }

    public Transaction(int id, string name, string category,
                       decimal amount, string type)
    {
        Id = id;
        Name = name;
        Category = category;
        Amount = amount;
        Type = type;
        Date = DateTime.Now;
    }
}

class Program
{
    static List<Transaction> transactions = new List<Transaction>();

    static string filePath = "transactions.txt";

    static void Main(string[] args)
    {
        LoadData();

        int choice = 0;

        do
        {
            try
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("     EXPENSE MANAGEMENT SYSTEM");
                Console.WriteLine("================================");

                Console.WriteLine("1. Add Income");
                Console.WriteLine("2. Add Expense");
                Console.WriteLine("3. View Income");
                Console.WriteLine("4. View Expenses");
                Console.WriteLine("5. Update Transaction");
                Console.WriteLine("6. Delete Transaction");
                Console.WriteLine("7. Search Transaction");
                Console.WriteLine("8. Total Income");
                Console.WriteLine("9. Total Expenses");
                Console.WriteLine("10. View Balance");
                Console.WriteLine("11. Monthly Summary");
                Console.WriteLine("12. Category Summary");
                Console.WriteLine("13. Date-wise Filter");
                Console.WriteLine("14. Top Spending Category");
                Console.WriteLine("15. Export Report");
                Console.WriteLine("16. Exit");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Enter a valid number!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddIncome();
                        break;

                    case 2:
                        AddExpense();
                        break;

                    case 3:
                        ViewIncome();
                        break;

                    case 4:
                        ViewExpenses();
                        break;

                    case 5:
                        UpdateTransaction();
                        break;

                    case 6:
                        DeleteTransaction();
                        break;

                    case 7:
                        SearchTransaction();
                        break;

                    case 8:
                        TotalIncome();
                        break;

                    case 9:
                        TotalExpenses();
                        break;

                    case 10:
                        ViewBalance();
                        break;

                    case 11:
                        MonthlySummary();
                        break;

                    case 12:
                        CategorySummary();
                        break;

                    case 13:
                        DateWiseFilter();
                        break;

                    case 14:
                        TopSpendingCategory();
                        break;

                    case 15:
                        ExportReport();
                        break;

                    case 16:
                        SaveData();
                        Console.WriteLine("Thank you for using the system!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

        } while (choice != 16);
    }

    // ADD INCOME

    static void AddIncome()
    {
        Console.Write("Enter income source: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter amount: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
            amount <= 0)
        {
            Console.WriteLine("Invalid amount!");
            return;
        }

        Console.Write("Enter date (dd/MM/yyyy): ");

        if (!DateTime.TryParseExact(
            Console.ReadLine(),
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            Console.WriteLine("Invalid date!");
            return;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid income name!");
            return;
        }

        int id = transactions.Count > 0 ?
                 transactions.Max(x => x.Id) + 1 : 1;

        Transaction t = new Transaction(
            id, name, "Income", amount, "Income");

        t.Date = date;

        transactions.Add(t);

        SaveData();

        Console.WriteLine("Income added successfully!");
    }

    // ADD EXPENSE

    static void AddExpense()
    {
        Console.Write("Enter expense name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter category: ");
        string category = Console.ReadLine() ?? "";

        Console.Write("Enter amount: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
            amount <= 0)
        {
            Console.WriteLine("Invalid amount!");
            return;
        }

        Console.Write("Enter date (dd/MM/yyyy): ");

        if (!DateTime.TryParseExact(
            Console.ReadLine(),
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            Console.WriteLine("Invalid date!");
            return;
        }

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(category))
        {
            Console.WriteLine("Invalid expense details!");
            return;
        }

        int id = transactions.Count > 0 ?
                 transactions.Max(x => x.Id) + 1 : 1;

        Transaction t = new Transaction(
            id, name, category, amount, "Expense");

        t.Date = date;

        transactions.Add(t);

        SaveData();

        Console.WriteLine("Expense added successfully!");
    }

    // VIEW INCOME

    static void ViewIncome()
    {
        Console.WriteLine("\n--- INCOME DETAILS ---");

        var result = transactions.Where(x => x.Type == "Income");

        if (!result.Any())
        {
            Console.WriteLine("No income records found.");
            return;
        }

        foreach (var t in result)
        {
            Console.WriteLine(
                $"{t.Id} | {t.Name} | Rs.{t.Amount} | {t.Date:dd/MM/yyyy}");
        }
    }

    // VIEW EXPENSES

    static void ViewExpenses()
    {
        Console.WriteLine("\n--- EXPENSE DETAILS ---");

        var result = transactions.Where(x => x.Type == "Expense");

        if (!result.Any())
        {
            Console.WriteLine("No expense records found.");
            return;
        }

        foreach (var t in result)
        {
            Console.WriteLine(
                $"{t.Id} | {t.Name} | {t.Category} | Rs.{t.Amount} | {t.Date:dd/MM/yyyy}");
        }
    }

    // UPDATE TRANSACTION

    static void UpdateTransaction()
    {
        ViewExpenses();

        Console.Write("\nEnter expense ID to update: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID!");
            return;
        }

        Transaction t = transactions.FirstOrDefault(
            x => x.Id == id && x.Type == "Expense");

        if (t == null)
        {
            Console.WriteLine("Expense not found!");
            return;
        }

        Console.Write("Enter new name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter new category: ");
        string category = Console.ReadLine() ?? "";

        Console.Write("Enter new amount: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
            amount <= 0)
        {
            Console.WriteLine("Invalid amount!");
            return;
        }

        Console.Write("Enter new date (dd/MM/yyyy): ");

        if (!DateTime.TryParseExact(
            Console.ReadLine(),
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            Console.WriteLine("Invalid date!");
            return;
        }

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(category))
        {
            Console.WriteLine("Invalid details!");
            return;
        }

        t.Name = name;
        t.Category = category;
        t.Amount = amount;
        t.Date = date;

        SaveData();

        Console.WriteLine("Transaction updated successfully!");
    }

    // DELETE TRANSACTION

    static void DeleteTransaction()
    {
        ViewExpenses();

        Console.Write("\nEnter expense ID to delete: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID!");
            return;
        }

        Transaction t = transactions.FirstOrDefault(
            x => x.Id == id && x.Type == "Expense");

        if (t == null)
        {
            Console.WriteLine("Expense not found!");
            return;
        }

        transactions.Remove(t);

        SaveData();

        Console.WriteLine("Transaction deleted successfully!");
    }

    // SEARCH TRANSACTION

    static void SearchTransaction()
    {
        Console.Write("Enter transaction name: ");
        string name = Console.ReadLine() ?? "";

        var result = transactions.Where(
            x => x.Name.IndexOf(
                name, StringComparison.OrdinalIgnoreCase) >= 0);

        if (!result.Any())
        {
            Console.WriteLine("No records found!");
            return;
        }

        foreach (var t in result)
        {
            Console.WriteLine(
                $"{t.Id} | {t.Name} | {t.Type} | Rs.{t.Amount} | {t.Date:dd/MM/yyyy}");
        }
    }

    // TOTAL INCOME

    static decimal TotalIncome()
    {
        decimal total = transactions
            .Where(x => x.Type == "Income")
            .Sum(x => x.Amount);

        Console.WriteLine("Total Income: Rs." + total);

        return total;
    }

    // TOTAL EXPENSES

    static decimal TotalExpenses()
    {
        decimal total = transactions
            .Where(x => x.Type == "Expense")
            .Sum(x => x.Amount);

        Console.WriteLine("Total Expenses: Rs." + total);

        return total;
    }

    // VIEW BALANCE

    static void ViewBalance()
    {
        decimal income = transactions
            .Where(x => x.Type == "Income")
            .Sum(x => x.Amount);

        decimal expense = transactions
            .Where(x => x.Type == "Expense")
            .Sum(x => x.Amount);

        Console.WriteLine("\n--- BALANCE DETAILS ---");

        Console.WriteLine("Total Income: Rs." + income);
        Console.WriteLine("Total Expenses: Rs." + expense);
        Console.WriteLine("Remaining Balance: Rs." + (income - expense));
    }

    // MONTHLY SUMMARY

    static void MonthlySummary()
    {
        Console.Write("Enter month (1-12): ");

        if (!int.TryParse(Console.ReadLine(), out int month) ||
            month < 1 || month > 12)
        {
            Console.WriteLine("Invalid month!");
            return;
        }

        Console.Write("Enter year: ");

        if (!int.TryParse(Console.ReadLine(), out int year) ||
            year < 1)
        {
            Console.WriteLine("Invalid year!");
            return;
        }

        var result = transactions.Where(
            x => x.Type == "Expense" &&
            x.Date.Month == month &&
            x.Date.Year == year);

        Console.WriteLine("\n--- MONTHLY SUMMARY ---");

        decimal total = 0;

        foreach (var t in result)
        {
            Console.WriteLine(
                t.Name + " : Rs." + t.Amount + " | " + t.Date.ToString("dd/MM/yyyy"));

            total += t.Amount;
        }

        Console.WriteLine("Monthly Expenses: Rs." + total);
    }

    // CATEGORY SUMMARY

    static void CategorySummary()
    {
        Console.WriteLine("\n--- CATEGORY SUMMARY ---");

        var result = transactions
            .Where(x => x.Type == "Expense")
            .GroupBy(x => x.Category);

        foreach (var group in result)
        {
            Console.WriteLine(
                group.Key + " : Rs." +
                group.Sum(x => x.Amount));
        }
    }

    // DATE-WISE FILTER

    static void DateWiseFilter()
    {
        Console.Write("Enter starting date (dd/MM/yyyy): ");

        if (!DateTime.TryParseExact(
            Console.ReadLine(),
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime fromDate))
        {
            Console.WriteLine("Invalid starting date!");
            return;
        }

        Console.Write("Enter ending date (dd/MM/yyyy): ");

        if (!DateTime.TryParseExact(
            Console.ReadLine(),
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime toDate))
        {
            Console.WriteLine("Invalid ending date!");
            return;
        }

        if (fromDate > toDate)
        {
            Console.WriteLine("Starting date cannot be after ending date!");
            return;
        }

        var result = transactions.Where(
            x => x.Date.Date >= fromDate.Date &&
                 x.Date.Date <= toDate.Date);

        Console.WriteLine("\n--- DATE-WISE TRANSACTIONS ---");

        if (!result.Any())
        {
            Console.WriteLine("No transactions found!");
            return;
        }

        foreach (var t in result)
        {
            Console.WriteLine(
                $"{t.Id} | {t.Name} | {t.Category} | Rs.{t.Amount} | {t.Type} | {t.Date:dd/MM/yyyy}");
        }
    }

    // TOP SPENDING CATEGORY

    static void TopSpendingCategory()
    {
        Console.WriteLine("\n--- TOP SPENDING CATEGORY ---");

        var result = transactions
            .Where(x => x.Type == "Expense")
            .GroupBy(x => x.Category)
            .Select(g => new
            {
                Category = g.Key,
                Total = g.Sum(x => x.Amount)
            })
            .OrderByDescending(x => x.Total)
            .FirstOrDefault();

        if (result == null)
        {
            Console.WriteLine("No expense records found!");
            return;
        }

        Console.WriteLine("Highest Spending Category: " + result.Category);
        Console.WriteLine("Total Amount Spent: Rs." + result.Total);
    }

    // EXPORT REPORT

    static void ExportReport()
    {
        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available to export!");
            return;
        }

        string reportPath = "ExpenseReport.csv";

        using (StreamWriter sw = new StreamWriter(reportPath))
        {
            sw.WriteLine("ID,Name,Category,Amount,Type,Date");

            foreach (var t in transactions)
            {
                sw.WriteLine(
                    $"{t.Id}," +
                    $"\"{t.Name.Replace("\"", "\"\"")}\"," +
                    $"\"{t.Category.Replace("\"", "\"\"")}\"," +
                    $"{t.Amount}," +
                    $"{t.Type}," +
                    $"{t.Date:dd/MM/yyyy}");
            }
        }

        Console.WriteLine("Report exported successfully!");

        Console.WriteLine("File Location: " +
            Path.GetFullPath(reportPath));
    }

    // SAVE DATA

    static void SaveData()
    {
        using (StreamWriter sw = new StreamWriter(filePath))
        {
            foreach (var t in transactions)
            {
                sw.WriteLine(
                    $"{t.Id}|{t.Name}|{t.Category}|{t.Amount}|{t.Type}|{t.Date:O}");
            }
        }
    }

    // LOAD DATA

    static void LoadData()
    {
        if (!File.Exists(filePath))
            return;

        foreach (string line in File.ReadAllLines(filePath))
        {
            string[] data = line.Split('|');
            0
            if (data.Length == 6 &&
                int.TryParse(data[0], out int id) &&
                decimal.TryParse(
                    data[3],
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal amount) &&
                DateTime.TryParse(
                    data[5],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTime date) &&
                (data[4] == "Income" || data[4] == "Expense"))
            {
                Transaction t = new Transaction(
                    id, data[1], data[2], amount, data[4]);

                t.Date = date;

                transactions.Add(t);
            }
        }
    }
}