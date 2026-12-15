using System.Globalization;
using BudgetTracker.Domain;
using BudgetTracker.Storage;

// LLM: Gemini; dodano raporty kategorii i filtrowanie transakcji dla wersji v0.4.0
IBudgetStorage storage = new JsonBudgetStorage("budget.json");
Budget budget = storage.Load();
var culture = CultureInfo.CurrentCulture;

Console.WriteLine("=== Domowy Budzet (v0.4.0) ===");
Console.WriteLine($"Wczytano transakcji z pliku: {budget.Transactions.Count}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Dodaj przychod");
    Console.WriteLine("2. Dodaj wydatek");
    Console.WriteLine("3. Pokaz wszystkie transakcje");
    Console.WriteLine("4. Pokaz podsumowanie budzetu");
    Console.WriteLine("5. Raport wydatkow wedlug kategorii");
    Console.WriteLine("6. Filtruj transakcje po kategorii");
    Console.WriteLine("7. Filtruj transakcje po zakresie dat");
    Console.WriteLine("0. Wyjscie");
    Console.Write("Wybierz opcje: ");

    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            AddTransactionFlow(budget, storage, TransactionType.Income, culture);
            break;
        case "2":
            AddTransactionFlow(budget, storage, TransactionType.Expense, culture);
            break;
        case "3":
            ShowTransactions(budget.Transactions, "Lista transakcji");
            break;
        case "4":
            ShowSummary(budget);
            break;
        case "5":
            ShowExpensesByCategory(budget);
            break;
        case "6":
            FilterByCategoryFlow(budget);
            break;
        case "7":
            FilterByDateRangeFlow(budget, culture);
            break;
        case "0":
            Console.WriteLine("Do zobaczenia!");
            return;
        default:
            Console.WriteLine("Nieznana opcja. Wybierz numer z menu.");
            break;
    }
}

static void AddTransactionFlow(Budget budget, IBudgetStorage storage, TransactionType type, CultureInfo culture)
{
    string label = type == TransactionType.Income ? "przychodu" : "wydatku";

    decimal amount = ReadDecimal($"Kwota {label}: ", culture);
    DateOnly date = ReadDateOnly("Data (RRRR-MM-DD lub Enter dla dzisiaj): ", culture);

    Console.Write("Kategoria: ");
    string category = Console.ReadLine() ?? string.Empty;

    Console.Write("Opis (opcjonalnie): ");
    string description = Console.ReadLine() ?? string.Empty;

    try
    {
        var transaction = new Transaction(date, amount, category, type, description);
        budget.AddTransaction(transaction);
        storage.Save(budget);
        Console.WriteLine("Dodano i zapisano transakcje.");
    }
    catch (InvalidTransactionException ex)
    {
        Console.WriteLine($"Blad walidacji: {ex.Message}");
    }
}

static decimal ReadDecimal(string prompt, CultureInfo culture)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim().Replace(',', '.');

        if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
            return value;

        Console.WriteLine("Podaj poprawna kwote liczbowa (np. 120.50 lub 120,50).");
    }
}

static DateOnly ReadDateOnly(string prompt, CultureInfo culture)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
            return DateOnly.FromDateTime(DateTime.Today);

        if (DateOnly.TryParseExact(input, "yyyy-MM-dd", culture, DateTimeStyles.None, out DateOnly exactDate)
            || DateOnly.TryParse(input, culture, DateTimeStyles.None, out exactDate))
        {
            return exactDate;
        }

        Console.WriteLine("Niepoprawny format daty. Uzyj RRRR-MM-DD (np. 2026-12-15) lub wcisnij Enter.");
    }
}

static void ShowTransactions(IReadOnlyList<Transaction> transactions, string header)
{
    if (transactions.Count == 0)
    {
        Console.WriteLine("Brak transakcji spelniajacych kryteria.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"--- {header} ---");
    foreach (var t in transactions)
    {
        string sign = t.Type == TransactionType.Income ? "+" : "-";
        string descPart = string.IsNullOrWhiteSpace(t.Description) ? string.Empty : $" ({t.Description})";
        Console.WriteLine($"{t.Date:yyyy-MM-dd} | {sign}{t.Amount:0.00} | {t.Category}{descPart}");
    }
}

static void ShowSummary(Budget budget)
{
    Console.WriteLine();
    Console.WriteLine("--- Podsumowanie ---");
    Console.WriteLine($"Przychody: {budget.GetTotalIncome():0.00}");
    Console.WriteLine($"Wydatki:   {budget.GetTotalExpenses():0.00}");
    Console.WriteLine($"Saldo:     {budget.GetBalance():0.00}");
}

static void ShowExpensesByCategory(Budget budget)
{
    var report = budget.GetExpensesByCategory();
    if (report.Count == 0)
    {
        Console.WriteLine("Brak wydatkow do wygenerowania raportu.");
        return;
    }

    decimal totalExpenses = budget.GetTotalExpenses();

    Console.WriteLine();
    Console.WriteLine("--- Wydatki wedlug kategorii ---");
    foreach (var entry in report)
    {
        decimal share = totalExpenses > 0 ? (entry.Value / totalExpenses) * 100m : 0m;
        Console.WriteLine($"{entry.Key,-18} | {entry.Value,10:0.00} ({share:0.0}%)");
    }
}

static void FilterByCategoryFlow(Budget budget)
{
    Console.Write("Podaj nazwe kategorii: ");
    string category = Console.ReadLine() ?? string.Empty;

    var filtered = budget.GetByCategory(category);
    ShowTransactions(filtered, $"Transakcje w kategorii: {category.Trim()}");
}

static void FilterByDateRangeFlow(Budget budget, CultureInfo culture)
{
    DateOnly from = ReadDateOnly("Data od (RRRR-MM-DD lub Enter dla dzisiaj): ", culture);
    DateOnly to = ReadDateOnly("Data do (RRRR-MM-DD lub Enter dla dzisiaj): ", culture);

    try
    {
        var filtered = budget.GetByDateRange(from, to);
        ShowTransactions(filtered, $"Transakcje od {from:yyyy-MM-dd} do {to:yyyy-MM-dd}");
    }
    catch (InvalidTransactionException ex)
    {
        Console.WriteLine($"Blad walidacji: {ex.Message}");
    }
}