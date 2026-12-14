using BudgetTracker.Domain;
using BudgetTracker.Storage;
using Xunit;

namespace BudgetTracker.Tests;

// LLM: Gemini; testy jednostkowe zapisu i odczytu JSON dla v0.3.0
public class JsonBudgetStorageTests
{
    [Fact]
    public void Load_WhenFileDoesNotExist_ReturnsEmptyBudget()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"budget_missing_{Guid.NewGuid()}.json");
        var storage = new JsonBudgetStorage(tempFile);

        Budget loaded = storage.Load();

        Assert.Empty(loaded.Transactions);
        Assert.Equal(0m, loaded.GetBalance());
    }

    [Fact]
    public void SaveAndLoad_PreservesTransactionsAndTotals()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"budget_test_{Guid.NewGuid()}.json");
        try
        {
            var budget = new Budget();
            budget.AddTransaction(new Transaction(
                new DateOnly(2026, 12, 14),
                3500m,
                "Wyplata",
                TransactionType.Income,
                "Grudzien"));
            budget.AddTransaction(new Transaction(
                new DateOnly(2026, 12, 14),
                120.50m,
                "Jedzenie",
                TransactionType.Expense,
                "Zakupy"));

            var storage = new JsonBudgetStorage(tempFile);
            storage.Save(budget);

            Budget loaded = storage.Load();

            Assert.Equal(2, loaded.Transactions.Count);
            Assert.Equal(3500m, loaded.GetTotalIncome());
            Assert.Equal(120.50m, loaded.GetTotalExpenses());
            Assert.Equal(3379.50m, loaded.GetBalance());
            Assert.Contains(loaded.Transactions, t => t.Category == "Jedzenie" && t.Description == "Zakupy");
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
}