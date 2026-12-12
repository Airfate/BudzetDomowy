using BudgetTracker.Domain;

namespace BudgetTracker.Tests;

public class BudgetTests
{
    [Fact]
    public void Transaction_WithNonPositiveAmount_ThrowsInvalidTransactionException()
    {
        Assert.Throws<InvalidTransactionException>(() =>
            new Transaction(new DateOnly(2026, 12, 12), 0m, "Jedzenie", TransactionType.Expense));

        Assert.Throws<InvalidTransactionException>(() =>
            new Transaction(new DateOnly(2026, 12, 12), -50m, "Jedzenie", TransactionType.Expense));
    }

    [Fact]
    public void Transaction_WithEmptyCategory_ThrowsInvalidTransactionException()
    {
        Assert.Throws<InvalidTransactionException>(() =>
            new Transaction(new DateOnly(2026, 12, 12), 100m, "   ", TransactionType.Income));
    }

    [Fact]
    public void Budget_CalculatesBalanceCorrectly()
    {
        var budget = new Budget();
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 1), 5000m, "Wynagrodzenie", TransactionType.Income));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 2), 1200m, "Czynsz", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 3), 300m, "Jedzenie", TransactionType.Expense));

        Assert.Equal(5000m, budget.GetTotalIncome());
        Assert.Equal(1500m, budget.GetTotalExpenses());
        Assert.Equal(3500m, budget.GetBalance());
    }

    [Fact]
    public void Budget_FiltersTransactionsByCategoryCaseInsensitive()
    {
        var budget = new Budget();
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 1), 50m, "Jedzenie", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 2), 80m, "jedzenie", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 3), 200m, "Transport", TransactionType.Expense));

        var foodTransactions = budget.GetByCategory("JEDZENIE");

        Assert.Equal(2, foodTransactions.Count);
        Assert.Equal(130m, foodTransactions.Sum(t => t.Amount));
    }
}