namespace BudgetTracker.Domain;

public class Transaction
{
    public Guid Id { get; }
    public DateOnly Date { get; }
    public decimal Amount { get; }
    public string Category { get; }
    public string Description { get; }
    public TransactionType Type { get; }

    public Transaction(DateOnly date, decimal amount, string category, TransactionType type, string description = "")
    {
        if (amount <= 0)
            throw new InvalidTransactionException("Kwota transakcji musi być większa od zera.");

        if (string.IsNullOrWhiteSpace(category))
            throw new InvalidTransactionException("Kategoria transakcji nie może być pusta.");

        Id = Guid.NewGuid();
        Date = date;
        Amount = amount;
        Category = category.Trim();
        Type = type;
        Description = description?.Trim() ?? string.Empty;
    }
}
