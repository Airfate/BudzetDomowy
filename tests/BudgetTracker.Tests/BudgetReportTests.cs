using BudgetTracker.Domain;
using Xunit;

namespace BudgetTracker.Tests;

// LLM: Gemini; testy raportowania kategorii i filtrowania po dacie dla v0.4.0
public class BudgetReportTests
{
    [Fact]
    public void GetExpensesByCategory_GroupsAndSortsDescending()
    {
        var budget = new Budget();
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 10), 50m, "Transport", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 11), 200m, "Jedzenie", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 12), 100m, "jedzenie", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 13), 4000m, "Wyplata", TransactionType.Income));

        var report = budget.GetExpensesByCategory();

        Assert.Equal(2, report.Count);
        Assert.Equal(300m, report["Jedzenie"]);
        Assert.Equal(50m, report["Transport"]);
        Assert.Equal("Jedzenie", report.Keys.First());
    }

    [Fact]
    public void GetByDateRange_ReturnsOnlyTransactionsWithinRangeSortedByDate()
    {
        var budget = new Budget();
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 1), 100m, "Jedzenie", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 15), 250m, "Rachunki", TransactionType.Expense));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 10), 500m, "Premia", TransactionType.Income));
        budget.AddTransaction(new Transaction(new DateOnly(2026, 12, 25), 80m, "Prezenty", TransactionType.Expense));

        var result = budget.GetByDateRange(new DateOnly(2026, 12, 5), new DateOnly(2026, 12, 20));

        Assert.Equal(2, result.Count);
        Assert.Equal(new DateOnly(2026, 12, 10), result[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 15), result[1].Date);
    }

    [Fact]
    public void GetByDateRange_WhenFromIsAfterTo_ThrowsInvalidTransactionException()
    {
        var budget = new Budget();

        Assert.Throws<InvalidTransactionException>(() =>
            budget.GetByDateRange(new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 10)));
    }
}