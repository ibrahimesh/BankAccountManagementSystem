using BAMS.UI;
using BankApp.Data;
using BankApp.Services;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ── Configuration ─────────────────────────────────────────────────────────────
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json.");

// ── Dependency Injection ───────────────────────────────────────────────────────
var services = new ServiceCollection();

services.AddDbContext<BankContext>(options =>
    options.UseSqlServer(connectionString));

// Services
services.AddScoped<CustomerService>();
services.AddScoped<AccountService>();
services.AddScoped<TransactionService>();

// UI Menus
services.AddScoped<CustomerMenu>();
services.AddScoped<AccountMenu>();
services.AddScoped<TransactionMenu>();
services.AddScoped<ReportMenu>();
services.AddScoped<MenuHandler>();

var serviceProvider = services.BuildServiceProvider();

// ── Auto-migrate on startup ────────────────────────────────────────────────────
try
{
    using var scope = serviceProvider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<BankContext>();
    Console.WriteLine("  Applying database migrations...");
    await context.Database.MigrateAsync();
    Console.WriteLine("  Database is up to date.");
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n  ERROR: Could not connect to the database.\n  {ex.Message}");
    Console.WriteLine("\n  Please check your connection string in appsettings.json.");
    Console.ResetColor();
    Console.WriteLine("\n  Press any key to exit...");
    Console.ReadKey(true);
    return;
}

// ── Launch Application ─────────────────────────────────────────────────────────
using var appScope = serviceProvider.CreateScope();
var menuHandler = appScope.ServiceProvider.GetRequiredService<MenuHandler>();
await menuHandler.RunAsync();