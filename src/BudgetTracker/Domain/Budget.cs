namespace BudgetTracker.Domain;

public class Budget
{
    private readonly List<Transaction> _transactions = new();

    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    public void AddTransaction(Transaction transaction)
    {
        if (transaction is null)
            throw new InvalidTransactionException("Kwota transakcji musi być większa od zera.");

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
}
