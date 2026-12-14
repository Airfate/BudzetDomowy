using BudgetTracker.Domain;

namespace BudgetTracker.Storage;

// LLM: Gemini; kontrakt warstwy zapisu i odczytu budzetu dla v0.3.0
public interface IBudgetStorage
{
    void Save(Budget budget);
    Budget Load();
}