namespace BudgetTracker.Domain;

// LLM: Gemini; dodano raportowanie kategorii i filtrowanie po dacie dla v0.4.0
public class Budget
{
    private readonly List<Transaction> _transactions = new();

    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    public void AddTransaction(Transaction transaction)
    {
        if (transaction is null)
            throw new InvalidTransactionException("Transakcja nie może być pusta.");

        _transactions.Add(transaction);
    }

    public decimal GetTotalIncome() =>
        _transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);

    public decimal GetTotalExpenses() =>
        _transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

    public decimal GetBalance() => GetTotalIncome() - GetTotalExpenses();

    public IReadOnlyList<Transaction> GetByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return Array.Empty<Transaction>();

        return _transactions
            .Where(t => t.Category.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyDictionary<string, decimal> GetExpensesByCategory()
    {
        return _transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Sum(t => t.Amount))
            .ToDictionary(
                g => g.First().Category,
                g => g.Sum(t => t.Amount),
                StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<Transaction> GetByDateRange(DateOnly from, DateOnly to)
    {
        if (from > to)
            throw new InvalidTransactionException("Data początkowa nie może być późniejsza niż data końcowa.");

        return _transactions
            .Where(t => t.Date >= from && t.Date <= to)
            .OrderBy(t => t.Date)
            .ToList()
            .AsReadOnly();
    }
}