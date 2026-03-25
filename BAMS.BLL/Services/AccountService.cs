using BankApp.Data;
using BankApp.Models;
using BankApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services;

public class AccountService
{
    private readonly BankContext _context;

    public AccountService(BankContext context)
    {
        _context = context;
    }

    public async Task<Account> OpenAccountAsync(int customerId, AccountType accountType)
    {
        bool customerExists = await _context.Customers
            .AnyAsync(c => c.Id == customerId && !c.IsDeleted);

        if (!customerExists)
            throw new KeyNotFoundException($"Customer with ID {customerId} not found.");

        var account = new Account
        {
            CustomerId = customerId,
            AccountType = accountType,
            Status = AccountStatus.Active
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        account.AccountNumber = $"ACC-{account.Id:D8}";
        await _context.SaveChangesAsync();

        return account;
    }

    public async Task<Account?> GetAccountByIdAsync(int accountId)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Include(a => a.Customer)
            .FirstOrDefaultAsync(a => a.Id == accountId);
    }

    public async Task<Account?> GetAccountByNumberAsync(string accountNumber)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Include(a => a.Customer)
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
    }

    public async Task<List<Account>> GetAccountsByCustomerAsync(int customerId)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderBy(a => a.OpenedAt)
            .ToListAsync();
    }

    public async Task CloseAccountAsync(int accountId)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId)
            ?? throw new KeyNotFoundException($"Account with ID {accountId} not found.");

        if (account.Status == AccountStatus.Closed)
            throw new InvalidOperationException("Account is already closed.");

        if (account.Balance != 0)
            throw new InvalidOperationException($"Cannot close account with non-zero balance. Current balance: {account.Balance:C}");

        account.Status = AccountStatus.Closed;
        account.ClosedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task<List<Account>> GetAccountsAboveThresholdAsync(decimal threshold)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Include(a => a.Customer)
            .Where(a => a.Balance > threshold && a.Status == AccountStatus.Active)
            .OrderByDescending(a => a.Balance)
            .ToListAsync();
    }

    public async Task<List<(Account Account, decimal TotalDeposits)>> GetTop5ByDepositsLastMonthAsync()
    {
        var since = DateTime.UtcNow.AddDays(-30);

        var results = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.Type == TransactionType.Deposit && t.OccurredAt >= since)
            .GroupBy(t => t.AccountId)
            .Select(g => new { AccountId = g.Key, Total = g.Sum(t => t.Amount) })
            .OrderByDescending(x => x.Total)
            .Take(5)
            .ToListAsync();

        var accountIds = results.Select(r => r.AccountId).ToList();
        var accounts = await _context.Accounts
            .AsNoTracking()
            .Include(a => a.Customer)
            .Where(a => accountIds.Contains(a.Id))
            .ToListAsync();

        return results
            .Select(r => (accounts.First(a => a.Id == r.AccountId), r.Total))
            .ToList();
    }

    public async Task<List<Account>> GetInactiveAccountsAsync()
    {
        var cutoff = DateTime.UtcNow.AddDays(-90);
        var activeAccountIds = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.OccurredAt >= cutoff)
            .Select(t => t.AccountId)
            .Distinct()
            .ToListAsync();

        return await _context.Accounts
            .AsNoTracking()
            .Include(a => a.Customer)
            .Where(a => a.Status == AccountStatus.Active && !activeAccountIds.Contains(a.Id))
            .ToListAsync();
    }
}