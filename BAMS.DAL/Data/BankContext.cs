using BankApp.Models;
using BankApp.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Security.Principal;
using System.Transactions;

namespace BankApp.Data;

public class BankContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Models.Transaction> Transactions { get; set; }

    public BankContext(DbContextOptions<BankContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── Customer ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.FullName).HasColumnType("nvarchar(150)").IsRequired();
            entity.Property(c => c.NationalId).HasColumnType("nvarchar(20)").IsRequired();
            entity.Property(c => c.Email).HasColumnType("nvarchar(100)").IsRequired();
            entity.Property(c => c.Phone).HasColumnType("nvarchar(20)").IsRequired();
            entity.Property(c => c.DateOfBirth).HasColumnType("date").IsRequired();
            entity.Property(c => c.CreatedAt).HasColumnType("datetime2").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(c => c.IsDeleted).HasColumnType("bit").HasDefaultValue(false);

            entity.HasIndex(c => c.NationalId).IsUnique().HasDatabaseName("IX_Customer_NationalId");
            entity.HasIndex(c => c.Email).IsUnique().HasDatabaseName("IX_Customer_Email");
        });

        // ── Account ───────────────────────────────────────────────────────────
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.AccountNumber).HasColumnType("nvarchar(20)").IsRequired();
            entity.Property(a => a.AccountType).HasConversion<string>().HasColumnType("nvarchar(20)").IsRequired();
            entity.Property(a => a.Balance).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            entity.Property(a => a.Status).HasConversion<string>().HasColumnType("nvarchar(20)").IsRequired();
            entity.Property(a => a.OpenedAt).HasColumnType("datetime2").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(a => a.ClosedAt).HasColumnType("datetime2").IsRequired(false);

            entity.HasIndex(a => a.AccountNumber).IsUnique().HasDatabaseName("IX_Account_AccountNumber");

            entity.HasOne(a => a.Customer)
                  .WithMany(c => c.Accounts)
                  .HasForeignKey(a => a.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Transaction ───────────────────────────────────────────────────────
        modelBuilder.Entity<Models.Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Type).HasConversion<string>().HasColumnType("nvarchar(20)").IsRequired();
            entity.Property(t => t.Amount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(t => t.BalanceAfter).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(t => t.Description).HasColumnType("nvarchar(255)").IsRequired(false);
            entity.Property(t => t.OccurredAt).HasColumnType("datetime2").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(t => t.RelatedAccountId).IsRequired(false);

            entity.HasOne(t => t.Account)
                  .WithMany(a => a.Transactions)
                  .HasForeignKey(t => t.AccountId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(t => t.RelatedAccount)
                  .WithMany(a => a.RelatedTransactions)
                  .HasForeignKey(t => t.RelatedAccountId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // ── Seed Data (Bonus) ─────────────────────────────────────────────────
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Alice Johnson", NationalId = "NID001", Email = "alice@example.com", Phone = "+1234567890", DateOfBirth = new DateTime(1990, 5, 15), CreatedAt = new DateTime(2024, 1, 1) },
            new Customer { Id = 2, FullName = "Bob Smith", NationalId = "NID002", Email = "bob@example.com", Phone = "+0987654321", DateOfBirth = new DateTime(1985, 3, 22), CreatedAt = new DateTime(2024, 1, 1) },
            new Customer { Id = 3, FullName = "Carol Davis", NationalId = "NID003", Email = "carol@example.com", Phone = "+1122334455", DateOfBirth = new DateTime(1995, 8, 10), CreatedAt = new DateTime(2024, 1, 1) }
        );

        modelBuilder.Entity<Account>().HasData(
            new Account { Id = 1, AccountNumber = "ACC-00000001", CustomerId = 1, AccountType = AccountType.Checking, Balance = 1500.00m, Status = AccountStatus.Active, OpenedAt = new DateTime(2024, 1, 1) },
            new Account { Id = 2, AccountNumber = "ACC-00000002", CustomerId = 1, AccountType = AccountType.Savings, Balance = 5000.00m, Status = AccountStatus.Active, OpenedAt = new DateTime(2024, 1, 1) },
            new Account { Id = 3, AccountNumber = "ACC-00000003", CustomerId = 2, AccountType = AccountType.Checking, Balance = 2500.00m, Status = AccountStatus.Active, OpenedAt = new DateTime(2024, 1, 1) },
            new Account { Id = 4, AccountNumber = "ACC-00000004", CustomerId = 3, AccountType = AccountType.Savings, Balance = 750.00m, Status = AccountStatus.Active, OpenedAt = new DateTime(2024, 1, 1) },
            new Account { Id = 5, AccountNumber = "ACC-00000005", CustomerId = 3, AccountType = AccountType.Checking, Balance = 300.00m, Status = AccountStatus.Active, OpenedAt = new DateTime(2024, 1, 1) }
        );
    }
}