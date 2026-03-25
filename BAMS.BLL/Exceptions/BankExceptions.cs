namespace BankApp.Exceptions;

public class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal RequestedAmount { get; }

    public InsufficientFundsException(decimal currentBalance, decimal requestedAmount)
        : base($"Insufficient funds. Balance: {currentBalance:C}, Requested: {requestedAmount:C}")
    {
        CurrentBalance = currentBalance;
        RequestedAmount = requestedAmount;
    }
}

public class AccountClosedException : Exception
{
    public string AccountNumber { get; }

    public AccountClosedException(string accountNumber)
        : base($"Account {accountNumber} is closed and cannot perform transactions.")
    {
        AccountNumber = accountNumber;
    }
}