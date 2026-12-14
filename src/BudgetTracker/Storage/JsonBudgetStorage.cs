using System.Text.Json;
using System.Text.Json.Serialization;
using BudgetTracker.Domain;

namespace BudgetTracker.Storage;

// LLM: Gemini; zapis i odczyt budzetu do pliku JSON dla v0.3.0
public class JsonBudgetStorage : IBudgetStorage
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonBudgetStorage(string filePath = "budget.json")
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Sciezka do pliku nie moze byc pusta.", nameof(filePath));

        _filePath = filePath;
    }

    public void Save(Budget budget)
    {
        if (budget is null)
            throw new ArgumentNullException(nameof(budget));

        var records = budget.Transactions
            .Select(t => new TransactionRecord(
                t.Date,
                t.Amount,
                t.Category,
                t.Type,
                t.Description))
            .ToList();

        string? directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(records, SerializerOptions);
        File.WriteAllText(_filePath, json);
    }

    public Budget Load()
    {
        var budget = new Budget();

        if (!File.Exists(_filePath))
            return budget;

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return budget;

        var records = JsonSerializer.Deserialize<List<TransactionRecord>>(json, SerializerOptions);
        if (records is null)
            return budget;

        foreach (var record in records)
        {
            var transaction = new Transaction(
                record.Date,
                record.Amount,
                record.Category,
                record.Type,
                record.Description);

            budget.AddTransaction(transaction);
        }

        return budget;
    }

    private sealed record TransactionRecord(
        DateOnly Date,
        decimal Amount,
        string Category,
        TransactionType Type,
        string Description);
}