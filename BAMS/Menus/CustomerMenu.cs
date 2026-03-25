using BankApp.Services;


namespace BAMS.UI;

public class CustomerMenu
{
    private readonly CustomerService _customerService;

    public CustomerMenu(CustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Müştəri İdarəetməsi");
            Console.WriteLine("  [1] Yeni müştəri yarat");
            Console.WriteLine("  [2] ID ilə müştəriyə bax");
            Console.WriteLine("  [3] Ada görə müştəri axtar");
            Console.WriteLine("  [4] Əlaqə məlumatlarını yenilə");
            Console.WriteLine("  [5] Müştərini sil (soft)");
            Console.WriteLine("  [6] Bütün aktiv müştəriləri göstər");
            Console.WriteLine("  [0] Geri");
            ConsoleHelper.PrintSeparator();
            Console.Write("  Seçim: ");
            var choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1": await CreateCustomerAsync(); break;
                    case "2": await ViewByIdAsync(); break;
                    case "3": await SearchByNameAsync(); break;
                    case "4": await UpdateContactAsync(); break;
                    case "5": await DeleteCustomerAsync(); break;
                    case "6": await ListCustomersAsync(); break;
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

    private async Task CreateCustomerAsync()
    {
        ConsoleHelper.PrintHeader("Yeni Müştəri Yarat");
        var fullName = ConsoleHelper.ReadNonEmpty("  Ad Soyad: ");
        var nationalId = ConsoleHelper.ReadNonEmpty("  Şəxsiyyət nömrəsi: ");
        var email = ConsoleHelper.ReadNonEmpty("  Email: ");
        var phone = ConsoleHelper.ReadNonEmpty("  Telefon: ");
        var dob = ConsoleHelper.ReadDate("  Doğum tarixi (yyyy-MM-dd): ");

        var customer = await _customerService.CreateCustomerAsync(fullName, nationalId, email, phone, dob);
        ConsoleHelper.WriteSuccess($"Müştəri yaradıldı! ID: {customer.Id}");
        ConsoleHelper.WaitForKey();
    }

    private async Task ViewByIdAsync()
    {
        int id = ConsoleHelper.ReadInt("  Müştəri ID daxil edin: ", 1);
        var customer = await _customerService.GetCustomerByIdAsync(id);

        if (customer is null) { ConsoleHelper.WriteError("Müştəri tapılmadı."); ConsoleHelper.WaitForKey(); return; }

        ConsoleHelper.PrintHeader("Müştəri Məlumatları");
        Console.WriteLine($"  ID:                  {customer.Id}");
        Console.WriteLine($"  Ad Soyad:            {customer.FullName}");
        Console.WriteLine($"  Şəxsiyyət nömrəsi:   {customer.NationalId}");
        Console.WriteLine($"  Email:               {customer.Email}");
        Console.WriteLine($"  Telefon:             {customer.Phone}");
        Console.WriteLine($"  Doğum tarixi:        {customer.DateOfBirth:yyyy-MM-dd}");
        Console.WriteLine($"  Yaradılma tarixi:    {customer.CreatedAt:yyyy-MM-dd}");
        Console.WriteLine($"  Hesablar:            {customer.Accounts.Count}");
        ConsoleHelper.WaitForKey();
    }

    private async Task SearchByNameAsync()
    {
        var name = ConsoleHelper.ReadNonEmpty("  Axtarış üçün ad daxil edin: ");
        var list = await _customerService.SearchByNameAsync(name);

        if (list.Count == 0) { ConsoleHelper.WriteInfo("Müştəri tapılmadı."); ConsoleHelper.WaitForKey(); return; }

        ConsoleHelper.PrintHeader($"Axtarış Nəticələri ({list.Count} tapıldı)");
        foreach (var c in list)
            Console.WriteLine($"  [{c.Id}] {c.FullName}  —  {c.Email}  —  {c.Phone}");

        ConsoleHelper.WaitForKey();
    }

    private async Task UpdateContactAsync()
    {
        int id = ConsoleHelper.ReadInt("  Müştəri ID daxil edin: ", 1);
        var email = ConsoleHelper.ReadNonEmpty("  Yeni email: ");
        var phone = ConsoleHelper.ReadNonEmpty("  Yeni telefon: ");

        await _customerService.UpdateContactInfoAsync(id, email, phone);
        ConsoleHelper.WriteSuccess("Əlaqə məlumatları yeniləndi.");
        ConsoleHelper.WaitForKey();
    }

    private async Task DeleteCustomerAsync()
    {
        int id = ConsoleHelper.ReadInt("  Silinəcək müştəri ID: ", 1);
        if (!ConsoleHelper.Confirm("  Bu müştərini silmək istədiyinizdən əminsiniz?"))
        {
            ConsoleHelper.WriteInfo("Ləğv edildi."); ConsoleHelper.WaitForKey(); return;
        }
        await _customerService.SoftDeleteCustomerAsync(id);
        ConsoleHelper.WriteSuccess("Müştəri silindi.");
        ConsoleHelper.WaitForKey();
    }

    private async Task ListCustomersAsync()
    {
        int page = 1;
        const int pageSize = 10;
        int total = await _customerService.CountActiveCustomersAsync();

        while (true)
        {
            var list = await _customerService.GetAllActiveCustomersAsync(page, pageSize);
            ConsoleHelper.PrintHeader($"Bütün Aktiv Müştərilər — Səhifə {page} / {(int)Math.Ceiling((double)total / pageSize)}");
            foreach (var c in list)
                Console.WriteLine($"  [{c.Id,4}] {c.FullName,-25} {c.Email,-30} {c.Phone}");
            ConsoleHelper.PrintSeparator();
            Console.WriteLine("  [N] Növbəti  [P] Əvvəlki  [0] Geri");
            Console.Write("  Seçim: ");
            var input = Console.ReadLine()?.Trim().ToUpper();
            if (input == "0") return;
            if (input == "N" && page * pageSize < total) page++;
            else if (input == "P" && page > 1) page--;
        }
    }
}