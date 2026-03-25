using BankApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BAMS.DAL.Data;

public class BankContextFactory : IDesignTimeDbContextFactory<BankContext>
{
    public BankContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BankContext>();

        optionsBuilder.UseSqlServer(
     "Server=DESKTOP-J66CRSR\\SQLEXPRESS;Database=BankAccountDB;Trusted_Connection=True;TrustServerCertificate=True;");

        return new BankContext(optionsBuilder.Options);
    }
}