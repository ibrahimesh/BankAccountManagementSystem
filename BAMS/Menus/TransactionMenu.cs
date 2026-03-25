using BankApp.Services;


namespace BAMS.UI;

public class TransactionMenu
{
    private readonly TransactionService _transactionService;

    public TransactionMenu(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Əməliyyatlar");
            Console.WriteLine("  [1] Pul yatır");
            Console.WriteLine("  [2] Pul çək");
            Console.WriteLine("  [3] Köçürmə (eyni müştəri)");
            Console.WriteLine("  [4] Əməliyyat tarixçəsinə bax");
            Console.WriteLine("  [5] Hesab xülasəsinə bax");
            Console.WriteLine("  [0] Geri");
            ConsoleHelper.PrintSeparator();
            Console.Write("  Seçim: ");
            var choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1": await DepositAsync(); break;
                    case "2": await WithdrawAsync(); break;
                    case "3": await TransferAsync(); break;
                    case "4": await ViewHistoryAsync(); break;
                    case "5": await ViewSummaryAsync(); break;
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

    private async Task DepositAsync()
    {
        ConsoleHelper.PrintHeader("Pul Yatır");
        int id = ConsoleHelper.ReadInt("  Hesab ID: ", 1);
        decimal amount = ConsoleHelper.ReadDecimal("  Məbləğ: ");
        Console.Write("  Təsvir (istəyə bağlı): ");
        var desc = Console.ReadLine()?.Trim();

        var tx = await _transactionService.DepositAsync(id, amount, string.IsNullOrEmpty(desc) ? null : desc);
        ConsoleHelper.WriteSuccess($"Pul uğurla yatırıldı! Yeni balans: {tx.BalanceAfter:C}");
        ConsoleHelper.WaitForKey();
    }

    private async Task WithdrawAsync()
    {
        ConsoleHelper.PrintHeader("Pul Çək");
        int id = ConsoleHelper.ReadInt("  Hesab ID: ", 1);
        decimal amount = ConsoleHelper.ReadDecimal("  Məbləğ: ");
        Console.Write("  Təsvir (istəyə bağlı): ");
        var desc = Console.ReadLine()?.Trim();

        var tx = await _transactionService.WithdrawAsync(id, amount, string.IsNullOrEmpty(desc) ? null : desc);
        ConsoleHelper.WriteSuccess($"Pul uğurla çəkildi! Yeni balans: {tx.BalanceAfter:C}");
        ConsoleHelper.WaitForKey();
    }

    private async Task TransferAsync()
    {
        ConsoleHelper.PrintHeader("Köçürmə");
        int fromId = ConsoleHelper.ReadInt("  Göndərən hesab ID: ", 1);
        int toId = ConsoleHelper.ReadInt("  Alan hesab ID:     ", 1);
        decimal amount = ConsoleHelper.ReadDecimal("  Məbləğ: ");
        Console.Write("  Təsvir (istəyə bağlı): ");
        var desc = Console.ReadLine()?.Trim();

        await _transactionService.TransferAsync(fromId, toId, amount, string.IsNullOrEmpty(desc) ? null : desc);
        ConsoleHelper.WriteSuccess("Köçürmə uğurla tamamlandı.");
        ConsoleHelper.WaitForKey();
    }

    private async Task ViewHistoryAsync()
    {
        int id = ConsoleHelper.ReadInt("  Hesab ID: ", 1);
        var history = await _transactionService.GetTransactionHistoryAsync(id);

        if (history.Count == 0) { ConsoleHelper.WriteInfo("Heç bir əməliyyat tapılmadı."); ConsoleHelper.WaitForKey(); return; }

        ConsoleHelper.PrintHeader($"Əməliyyat Tarixçəsi — Hesab {id}");
        Console.WriteLine($"  {"Tarix",-20} {"Növ",-12} {"Məbləğ",10} {"Sonrakı Balans",14} {"Təsvir"}");
        ConsoleHelper.PrintSeparator('-', 75);
        foreach (var t in history)
            Console.WriteLine($"  {t.OccurredAt:yyyy-MM-dd HH:mm,-20} {t.Type,-12} {t.Amount,10:C} {t.BalanceAfter,14:C} {t.Description}");
        ConsoleHelper.WaitForKey();
    }

    private async Task ViewSummaryAsync()
    {
        int id = ConsoleHelper.ReadInt("  Hesab ID: ", 1);
        var (deposits, withdrawals, net) = await _transactionService.GetSummaryAsync(id);

        ConsoleHelper.PrintHeader($"Əməliyyat Xülasəsi — Hesab {id}");
        Console.WriteLine($"  Ümumi yatırılan:   {deposits,12:C}");
        Console.WriteLine($"  Ümumi çəkilən:     {withdrawals,12:C}");
        ConsoleHelper.PrintSeparator('-', 32);
        Console.WriteLine($"  Xalis dəyişiklik:  {net,12:C}");
        ConsoleHelper.WaitForKey();
    }
}