using System.Globalization;
using BudgetTracker.Domain;

// LLM: Gemini; dodano interaktywne menu konsolowe dla wersji v0.2.0
var budget = new Budget();
var culture = CultureInfo.CurrentCulture;

Console.WriteLine("=== Domowy Budzet (v0.2.0) ===");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Dodaj przychod");
    Console.WriteLine("2. Dodaj wydatek");
    Console.WriteLine("3. Pokaz wszystkie transakcje");
    Console.WriteLine("4. Pokaz podsumowanie budzetu");
    Console.WriteLine("0. Wyjscie");
    Console.Write("Wybierz opcje: ");

    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            AddTransactionFlow(budget, TransactionType.Income, culture);
            break;
        case "2":
            AddTransactionFlow(budget, TransactionType.Expense, culture);
            break;
        case "3":
            ShowTransactions(budget);
            break;
        case "4":
            ShowSummary(budget);
            break;
        case "0":
            Console.WriteLine("Do zobaczenia!");
            return;
        default:
            Console.WriteLine("Nieznana opcja. Wybierz numer z menu.");
            break;
    }
}

static void AddTransactionFlow(Budget budget, TransactionType type, CultureInfo culture)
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
        Console.WriteLine("Dodano transakcje.");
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

        Console.WriteLine("Niepoprawny format daty. Uzyj RRRR-MM-DD (np. 2026-12-14) lub wcisnij Enter.");
    }
}

static void ShowTransactions(Budget budget)
{
    if (budget.Transactions.Count == 0)
    {
        Console.WriteLine("Brak zapisanych transakcji.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("--- Lista transakcji ---");
    foreach (var t in budget.Transactions)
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