namespace BudgetTracker.Domain;

public class InvalidTransactionException : Exception
{
    public InvalidTransactionException(string message) : base(message) { }
}
