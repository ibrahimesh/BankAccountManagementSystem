

namespace BAMS.UI;

public class MenuHandler
{
    private readonly CustomerMenu _customerMenu;
    private readonly AccountMenu _accountMenu;
    private readonly TransactionMenu _transactionMenu;
    private readonly ReportMenu _reportMenu;

    public MenuHandler(
        CustomerMenu customerMenu,
        AccountMenu accountMenu,
        TransactionMenu transactionMenu,
        ReportMenu reportMenu)
    {
        _customerMenu = customerMenu;
        _accountMenu = accountMenu;
        _transactionMenu = transactionMenu;
        _reportMenu = reportMenu;
    }

    public async Task RunAsync()
    {
        Console.Clear();
        PrintWelcome();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("  ============================================");
            Console.WriteLine("      BANK HESAB İDARƏETMƏ SİSTEMİ");
            Console.WriteLine("  ============================================");
            Console.WriteLine("    [1]  Müştəri İdarəetməsi");
            Console.WriteLine("    [2]  Hesab İdarəetməsi");
            Console.WriteLine("    [3]  Əməliyyatlar");
            Console.WriteLine("    [4]  Hesabatlar");
            Console.WriteLine("    [0]  Çıxış");
            Console.WriteLine("  --------------------------------------------");
            Console.Write("    Seçim edin: ");

            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    Console.Clear();
                    await _customerMenu.ShowAsync();
                    Console.Clear();
                    break;
                case "2":
                    Console.Clear();
                    await _accountMenu.ShowAsync();
                    Console.Clear();
                    break;
                case "3":
                    Console.Clear();
                    await _transactionMenu.ShowAsync();
                    Console.Clear();
                    break;
                case "4":
                    Console.Clear();
                    await _reportMenu.ShowAsync();
                    Console.Clear();
                    break;
                case "0":
                    PrintGoodbye();
                    return;
                default:
                    ConsoleHelper.WriteWarning("Yanlış seçim. Zəhmət olmasa 0-4 arasında seçin.");
                    break;
            }
        }
    }

    private static void PrintWelcome()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine("  ╔════════════════════════════════════════════╗");
        Console.WriteLine("  ║        BANK HESAB İDARƏETMƏ SİSTEMİ        ║");
        Console.WriteLine("  ║                                            ║");
        Console.WriteLine("  ╚════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    private static void PrintGoodbye()
    {
        Console.WriteLine();
        ConsoleHelper.WriteSuccess("Sistemdən istifadə etdiyiniz üçün təşəkkür edirik. Görüşənədək!");
        Console.WriteLine();
    }
}