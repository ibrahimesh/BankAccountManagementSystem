using BankApp.Models.Enums;
using BankApp.Services;


namespace BAMS.UI;

public class AccountMenu
{
    private readonly AccountService _accountService;

    public AccountMenu(AccountService accountService)
    {
        _accountService = accountService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Hesab İdarəetməsi");
            Console.WriteLine("  [1] Yeni hesab aç");
            Console.WriteLine("  [2] Hesab məlumatlarına bax");
            Console.WriteLine("  [3] Hesabı bağla");
            Console.WriteLine("  [4] Müştərinin hesablarını göstər");
            Console.WriteLine("  [0] Geri");
            ConsoleHelper.PrintSeparator();
            Console.Write("  Seçim: ");
            var choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1": await OpenAccountAsync(); break;
                    case "2": await ViewAccountAsync(); break;
                    case "3": await CloseAccountAsync(); break;
                    case "4": await ListCustomerAccountsAsync(); break;
                    case "0": return;
                    default: ConsoleHelper.WriteWarning("Yanlış seçim. Yenidən cəhd edin."); break;
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteError(ex.Message);
                ConsoleHelper.WaitForKey();
            }
        }
    }

    private async Task OpenAccountAsync()
    {
        ConsoleHelper.PrintHeader("Yeni Hesab Aç");
        int customerId = ConsoleHelper.ReadInt("  Müştəri ID: ", 1);
        Console.WriteLine("  Hesab növü:");
        Console.WriteLine("    [1] Cari");
        Console.WriteLine("    [2] Əmanət");
        int typeChoice = ConsoleHelper.ReadInt("  Növü seçin: ", 1, 2);
        var accountType = typeChoice == 1 ? AccountType.Checking : AccountType.Savings;

        var account = await _accountService.OpenAccountAsync(customerId, accountType);
        ConsoleHelper.WriteSuccess($"Hesab açıldı! Nömrə: {account.AccountNumber}  Növ: {account.AccountType}");
        ConsoleHelper.WaitForKey();
    }

    private async Task ViewAccountAsync()
    {
        int id = ConsoleHelper.ReadInt("  Hesab ID daxil edin: ", 1);
        var account = await _accountService.GetAccountByIdAsync(id);

        if (account is null) { ConsoleHelper.WriteError("Hesab tapılmadı."); ConsoleHelper.WaitForKey(); return; }

        ConsoleHelper.PrintHeader("Hesab Məlumatları");
        Console.WriteLine($"  ID:               {account.Id}");
        Console.WriteLine($"  Hesab nömrəsi:    {account.AccountNumber}");
        Console.WriteLine($"  Müştəri:          {account.Customer.FullName} (ID: {account.CustomerId})");
        Console.WriteLine($"  Növ:              {account.AccountType}");
        Console.WriteLine($"  Balans:           {account.Balance:C}");
        Console.WriteLine($"  Status:           {account.Status}");
        Console.WriteLine($"  Açılma tarixi:    {account.OpenedAt:yyyy-MM-dd}");
        if (account.ClosedAt.HasValue)
            Console.WriteLine($"  Bağlanma tarixi:  {account.ClosedAt:yyyy-MM-dd}");
        ConsoleHelper.WaitForKey();
    }

    private async Task CloseAccountAsync()
    {
        int id = ConsoleHelper.ReadInt("  Bağlanacaq hesab ID: ", 1);
        if (!ConsoleHelper.Confirm("  Bu hesabı bağlamaq istədiyinizdən əminsiniz?"))
        { ConsoleHelper.WriteInfo("Ləğv edildi."); ConsoleHelper.WaitForKey(); return; }

        await _accountService.CloseAccountAsync(id);
        ConsoleHelper.WriteSuccess("Hesab uğurla bağlandı.");
        ConsoleHelper.WaitForKey();
    }

    private async Task ListCustomerAccountsAsync()
    {
        int customerId = ConsoleHelper.ReadInt("  Müştəri ID daxil edin: ", 1);
        var accounts = await _accountService.GetAccountsByCustomerAsync(customerId);

        if (accounts.Count == 0) { ConsoleHelper.WriteInfo("Bu müştəriyə aid hesab tapılmadı."); ConsoleHelper.WaitForKey(); return; }

        ConsoleHelper.PrintHeader($"Müştəri {customerId} — Hesablar");
        Console.WriteLine($"  {"ID",-5} {"Hesab Nömrəsi",-16} {"Növ",-10} {"Balans",12} {"Status",-8} {"Açılma",-12}");
        ConsoleHelper.PrintSeparator('-', 70);
        foreach (var a in accounts)
            Console.WriteLine($"  {a.Id,-5} {a.AccountNumber,-16} {a.AccountType,-10} {a.Balance,12:C} {a.Status,-8} {a.OpenedAt:yyyy-MM-dd}");
        ConsoleHelper.WaitForKey();
    }
}