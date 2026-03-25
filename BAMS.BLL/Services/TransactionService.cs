using BankApp.Data;
using BankApp.Exceptions;
using BankApp.Models;
using BankApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services;

public class TransactionService
{
    private readonly BankContext _context;

    public TransactionService(BankContext context)
    {
        _context = context;
    }

    public async Task<Transaction> DepositAsync(int accountId, decimal amount, string? description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be greater than zero.");

        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId)
            ?? throw new KeyNotFoundException($"Account with ID {accountId} not found.");

        if (account.Status == AccountStatus.Closed)
            throw new AccountClosedException(account.AccountNumber);

        account.Balance += amount;

        var tx = new Transaction
        {
            AccountId = accountId,
            Type = TransactionType.Deposit,
            Amount = amount,
            BalanceAfter = account.Balance,
            Description = description ?? "Deposit"
        };

        _context.Transactions.Add(tx);
        await _context.SaveChangesAsync();
        return tx;
    }

    public async Task<Transaction> WithdrawAsync(int accountId, decimal amount, string? description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be greater than zero.");

        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId)
            ?? throw new KeyNotFoundException($"Account with ID {accountId} not found.");

        if (account.Status == AccountStatus.Closed)
            throw new AccountClosedException(account.AccountNumber);

        if (account.Balance < amount)
            throw new InsufficientFundsException(account.Balance, amount);

        account.Balance -= amount;

        var tx = new Transaction
        {
            AccountId = accountId,
            Type = TransactionType.Withdrawal,
            Amount = amount,
            BalanceAfter = account.Balance,
            Description = description ?? "Withdrawal"
        };

        _context.Transactions.Add(tx);
        await _context.SaveChangesAsync();
        return tx;
    }

    public async Task TransferAsync(int fromAccountId, int toAccountId, decimal amount, string? description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Transfer amount must be greater than zero.");

        if (fromAccountId == toAccountId)
            throw new ArgumentException("Cannot transfer to the same account.");

        var fromAccount = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == fromAccountId)
            ?? throw new KeyNotFoundException($"Source account with ID {fromAccountId} not found.");

        var toAccount = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == toAccountId)
            ?? throw new KeyNotFoundException($"Destination account with ID {toAccountId} not found.");

        if (fromAccount.CustomerId != toAccount.CustomerId)
            throw new InvalidOperationException("Transfers are only allowed between accounts of the same customer.");

        if (fromAccount.Status == AccountStatus.Closed)
            throw new AccountClosedException(fromAccount.AccountNumber);

        if (toAccount.Status == AccountStatus.Closed)
            throw new AccountClosedException(toAccount.AccountNumber);

        if (fromAccount.Balance < amount)
            throw new InsufficientFundsException(fromAccount.Balance, amount);

        // Use EF Core database transaction for atomicity
        await using var dbTx = await _context.Database.BeginTransactionAsync();
        try
        {
            fromAccount.Balance -= amount;
            toAccount.Balance += amount;

            var debitTx = new Transaction
            {
                AccountId = fromAccountId,
                Type = TransactionType.Transfer,
                Amount = amount,
                BalanceAfter = fromAccount.Balance,
                Description = description ?? $"Transfer to {toAccount.AccountNumber}",
                RelatedAccountId = toAccountId
            };

            var creditTx = new Transaction
            {
                AccountId = toAccountId,
                Type = TransactionType.Transfer,
                Amount = amount,
                BalanceAfter = toAccount.Balance,
                Description = description ?? $"Transfer from {fromAccount.AccountNumber}",
                RelatedAccountId = fromAccountId
            };

            _context.Transactions.AddRange(debitTx, creditTx);
            await _context.SaveChangesAsync();
            await dbTx.CommitAsync();
        }
        catch
        {
            await dbTx.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Transaction>> GetTransactionHistoryAsync(int accountId)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.OccurredAt)
            .ToListAsync();
    }

    public async Task<(decimal TotalDeposits, decimal TotalWithdrawals, decimal NetChange)> GetSummaryAsync(int accountId)
    {
        var summary = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .GroupBy(t => 1)
            .Select(g => new
            {
                TotalDeposits = g.Where(t => t.Type == TransactionType.Deposit).Sum(t => (decimal?)t.Amount) ?? 0,
                TotalWithdrawals = g.Where(t => t.Type == TransactionType.Withdrawal || t.Type == TransactionType.Transfer).Sum(t => (decimal?)t.Amount) ?? 0
            })
            .FirstOrDefaultAsync();

        decimal deposits = summary?.TotalDeposits ?? 0;
        decimal withdrawals = summary?.TotalWithdrawals ?? 0;
        return (deposits, withdrawals, deposits - withdrawals);
    }
}