using BankApp.Services;


namespace BAMS.UI;

public class ReportMenu
{
    private readonly AccountService _accountService;

    public ReportMenu(AccountService accountService)
    {
        _accountService = accountService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Hesabatlar");
            Console.WriteLine("  [1] Balans həddindən yuxarı hesablar");
            Console.WriteLine("  [2] Son 30 gündə ən çox pul yatıran 5 hesab");
            Console.WriteLine("  [3] 90 gündür fəaliyyətsiz hesablar");
            Console.WriteLine("  [0] Geri");
            ConsoleHelper.PrintSeparator();
            Console.Write("  Seçim: ");
            var choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1": await BalanceThresholdReportAsync(); break;
                    case "2": await TopDepositorsReportAsync(); break;
                    case "3": await InactiveAccountsReportAsync(); break;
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

    private async Task BalanceThresholdReportAsync()
    {
        ConsoleHelper.PrintHeader("Balans Həddindən Yuxarı Hesablar");
        decimal threshold = ConsoleHelper.ReadDecimal("  Minimum balans daxil edin: ", 0);

        var accounts = await _accountService.GetAccountsAboveThresholdAsync(threshold);

        if (accounts.Count == 0)
        {
            ConsoleHelper.WriteInfo($"Balansı {threshold:C}-dən yuxarı aktiv hesab tapılmadı.");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"  {"ID",-5} {"Hesab Nömrəsi",-16} {"Müştəri",-25} {"Növ",-10} {"Balans",12}");
        ConsoleHelper.PrintSeparator('-', 72);
        foreach (var a in accounts)
            Console.WriteLine($"  {a.Id,-5} {a.AccountNumber,-16} {a.Customer.FullName,-25} {a.AccountType,-10} {a.Balance,12:C}");

        ConsoleHelper.WriteInfo($"Cəmi: {accounts.Count} hesab tapıldı.");
        ConsoleHelper.WaitForKey();
    }

    private async Task TopDepositorsReportAsync()
    {
        ConsoleHelper.PrintHeader("Ən Çox Pul Yatıran 5 Hesab — Son 30 Gün");

        var results = await _accountService.GetTop5ByDepositsLastMonthAsync();

        if (results.Count == 0)
        {
            ConsoleHelper.WriteInfo("Son 30 gündə heç bir pul yatırma əməliyyatı yoxdur.");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"  {"Sıra",-5} {"Hesab Nömrəsi",-16} {"Müştəri",-25} {"Ümumi Yatırılan",16}");
        ConsoleHelper.PrintSeparator('-', 65);
        int rank = 1;
        foreach (var (account, total) in results)
            Console.WriteLine($"  {rank++,-5} {account.AccountNumber,-16} {account.Customer.FullName,-25} {total,16:C}");

        ConsoleHelper.WaitForKey();
    }

    private async Task InactiveAccountsReportAsync()
    {
        ConsoleHelper.PrintHeader("Fəaliyyətsiz Hesablar — Son 90 Gündə Əməliyyat Yoxdur");

        var accounts = await _accountService.GetInactiveAccountsAsync();

        if (accounts.Count == 0)
        {
            ConsoleHelper.WriteInfo("Bütün aktiv hesablarda son zamanlarda əməliyyat olub.");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"  {"ID",-5} {"Hesab Nömrəsi",-16} {"Müştəri",-25} {"Növ",-10} {"Balans",12} {"Açılma",-12}");
        ConsoleHelper.PrintSeparator('-', 83);
        foreach (var a in accounts)
            Console.WriteLine($"  {a.Id,-5} {a.AccountNumber,-16} {a.Customer.FullName,-25} {a.AccountType,-10} {a.Balance,12:C} {a.OpenedAt:yyyy-MM-dd}");

        ConsoleHelper.WriteWarning($"{accounts.Count} fəaliyyətsiz hesab tapıldı.");
        ConsoleHelper.WaitForKey();
    }
}