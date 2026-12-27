using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

record Offer(string Shop, string Product, string Category, decimal Price, bool InStock);
record WishItem(string Product, decimal MaxPrice);

class Program
{
    static List<Offer> _offers = new();

    static readonly List<WishItem> _wishes = new()
    {
        new("Ноутбук Lenovo IdeaPad 5", 26000m),
        new("Смартфон Samsung Galaxy S24", 32000m),
        new("Миша Logitech MX Master 3S", 3800m),
        new("Смартфон iPhone 15", 37000m),
        new("Ігрова гарнітура HyperX Cloud", 3500m)
    };

    static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 1, 8);

            isRunning = choice switch
            {
                1 => false,
                2 => await HandleLoadAsync(parallel: true),
                3 => await HandleLoadAsync(parallel: false),
                4 => HandleCheapestOffers(),
                5 => HandleCategoryStats(),
                6 => HandlePriceRangeSearch(),
                7 => HandleWishlist(),
                8 => await HandleSaveReportAsync(),
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n=== Порівняння цін в інтернет-магазинах ===");
        Console.WriteLine("1. Вихід");
        Console.WriteLine("2. Завантажити пропозиції (одночасно)");
        Console.WriteLine("3. Завантажити пропозиції (послідовно)");
        Console.WriteLine("4. Найдешевша пропозиція кожного товару");
        Console.WriteLine("5. Статистика за категоріями");
        Console.WriteLine("6. Пошук у ціновому діапазоні");
        Console.WriteLine("7. Список бажань");
        Console.WriteLine("8. Зберегти звіт у JSON-файл");
    }

    static async Task<List<Offer>> LoadTechnoMarketAsync()
    {
        await Task.Delay(2000);
        return new List<Offer>
        {
            new("ТехноМаркет", "Ноутбук Lenovo IdeaPad 5", "Ноутбуки", 25999m, true),
            new("ТехноМаркет", "Ноутбук ASUS ZenBook 14", "Ноутбуки", 42500m, true),
            new("ТехноМаркет", "Смартфон Samsung Galaxy S24", "Смартфони", 32499m, true),
            new("ТехноМаркет", "Смартфон iPhone 15", "Смартфони", 37999m, false),
            new("ТехноМаркет", "Смартфон Xiaomi 14", "Смартфони", 28999m, true),
            new("ТехноМаркет", "Миша Logitech MX Master 3S", "Аксесуари", 3799m, true),
            new("ТехноМаркет", "Клавіатура Keychron K2", "Аксесуари", 4199m, true),
            new("ТехноМаркет", "Ігрова гарнітура HyperX Cloud", "Аксесуари", 3299m, false)
        };
    }

    static async Task<List<Offer>> LoadCyfraPlusAsync()
    {
        await Task.Delay(1500);
        return new List<Offer>
        {
            new("ЦифраПлюс", "Ноутбук Lenovo IdeaPad 5", "Ноутбуки", 26450m, true),
            new("ЦифраПлюс", "Ноутбук ASUS ZenBook 14", "Ноутбуки", 41900m, true),
            new("ЦифраПлюс", "Ноутбук Apple MacBook Air M2", "Ноутбуки", 48999m, true),
            new("ЦифраПлюс", "Смартфон Samsung Galaxy S24", "Смартфони", 31899m, true),
            new("ЦифраПлюс", "Смартфон iPhone 15", "Смартфони", 36999m, true),
            new("ЦифраПлюс", "Миша Logitech MX Master 3S", "Аксесуари", 3650m, true),
            new("ЦифраПлюс", "Клавіатура Keychron K2", "Аксесуари", 4350m, false),
            new("ЦифраПлюс", "Ігрова гарнітура HyperX Cloud", "Аксесуари", 3199m, false)
        };
    }

    static async Task<List<Offer>> LoadElectroSvitAsync()
    {
        await Task.Delay(1000);
        return new List<Offer>
        {
            new("Електросвіт", "Ноутбук Lenovo IdeaPad 5", "Ноутбуки", 25499m, false),
            new("Електросвіт", "Ноутбук ASUS ZenBook 14", "Ноутбуки", 42200m, true),
            new("Електросвіт", "Ноутбук Apple MacBook Air M2", "Ноутбуки", 48500m, true),
            new("Електросвіт", "Смартфон Samsung Galaxy S24", "Смартфони", 32999m, true),
            new("Електросвіт", "Смартфон iPhone 15", "Смартфони", 36499m, true),
            new("Електросвіт", "Смартфон Xiaomi 14", "Смартфони", 28499m, true),
            new("Електросвіт", "Миша Logitech MX Master 3S", "Аксесуари", 3799m, true),
            new("Електросвіт", "Ігрова гарнітура HyperX Cloud", "Аксесуари", 3399m, false)
        };
    }

    static async Task<bool> HandleLoadAsync(bool parallel)
    {
        Console.WriteLine(parallel
            ? "Одночасне завантаження пропозицій..."
            : "Послідовне завантаження пропозицій...");

        var sw = Stopwatch.StartNew();
        List<Offer>[] parts;

        if (parallel)
        {
            parts = await Task.WhenAll(
                LoadTechnoMarketAsync(),
                LoadCyfraPlusAsync(),
                LoadElectroSvitAsync());
        }
        else
        {
            parts = new[]
            {
                await LoadTechnoMarketAsync(),
                await LoadCyfraPlusAsync(),
                await LoadElectroSvitAsync()
            };
        }

        sw.Stop();
        _offers = parts.SelectMany(p => p).ToList();
        Console.WriteLine($"Завантажено пропозицій: {_offers.Count}. Час виконання: {sw.ElapsedMilliseconds} мс.");
        return true;
    }

    static bool HandleCheapestOffers()
    {
        if (!HasData())
        {
            return true;
        }

        var cheapest = _offers
            .GroupBy(o => o.Product)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var best = g.Where(o => o.InStock).MinBy(o => o.Price);
                return new
                {
                    Product = g.Key,
                    InStock = g.Any(o => o.InStock),
                    Shop = best?.Shop,
                    Price = best?.Price
                };
            });

        Console.WriteLine("Найдешевші наявні пропозиції:");
        foreach (var item in cheapest)
        {
            if (item.InStock && item.Price.HasValue)
            {
                Console.WriteLine($"  - {item.Product}: {item.Price.Value:F2} грн ({item.Shop})");
            }
            else
            {
                Console.WriteLine($"  - {item.Product}: немає в наявності");
            }
        }

        return true;
    }

    static bool HandleCategoryStats()
    {
        if (!HasData())
        {
            return true;
        }

        var stats = _offers
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                Count = g.Count(),
                MinPrice = g.Min(o => o.Price),
                AvgPrice = g.Average(o => o.Price),
                MaxPrice = g.Max(o => o.Price)
            })
            .OrderBy(s => s.Category);

        Console.WriteLine("Статистика за категоріями:");
        foreach (var s in stats)
        {
            Console.WriteLine(
                $"  - {s.Category}: {s.Count} проп. | Мін: {s.MinPrice:F2} | Сер: {s.AvgPrice:F2} | Макс: {s.MaxPrice:F2} грн");
        }

        return true;
    }

    static bool HandlePriceRangeSearch()
    {
        if (!HasData())
        {
            return true;
        }

        decimal minPrice = ReadDecimal("Мінімальна ціна (грн): ", 0m);
        decimal maxPrice = ReadDecimal("Максимальна ціна (грн): ", 0m);

        if (minPrice > maxPrice)
        {
            Console.WriteLine("Мінімальна ціна не може бути більшою за максимальну.");
            return true;
        }

        var found = _offers
            .Where(o => o.InStock && o.Price >= minPrice && o.Price <= maxPrice)
            .OrderBy(o => o.Price)
            .ThenBy(o => o.Shop)
            .Select(o => new { o.Product, o.Shop, o.Price })
            .ToList();

        if (!found.Any())
        {
            Console.WriteLine("У цьому діапазоні немає наявних товарів.");
            return true;
        }

        Console.WriteLine($"Наявні пропозиції від {minPrice:F2} до {maxPrice:F2} грн:");
        foreach (var f in found)
        {
            Console.WriteLine($"  - {f.Price:F2} грн | {f.Shop} | {f.Product}");
        }

        return true;
    }

    static bool HandleWishlist()
    {
        if (!HasData())
        {
            return true;
        }

        var matches =
            (from w in _wishes
             join o in _offers on w.Product equals o.Product
             where o.InStock && o.Price <= w.MaxPrice
             orderby w.Product, o.Price
             select new { w.Product, w.MaxPrice, o.Shop, o.Price })
            .ToList();

        if (!matches.Any())
        {
            Console.WriteLine("Жодна пропозиція не відповідає списку бажань.");
            return true;
        }

        Console.WriteLine("Відповідності списку бажань:");
        foreach (var m in matches)
        {
            Console.WriteLine($"  - {m.Product} (до {m.MaxPrice:F2} грн): {m.Price:F2} грн у «{m.Shop}»");
        }

        return true;
    }

    static async Task<bool> HandleSaveReportAsync()
    {
        if (!HasData())
        {
            return true;
        }

        var report = _offers
            .GroupBy(o => o.Product)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var best = g.Where(o => o.InStock).MinBy(o => o.Price);
                return new
                {
                    Product = g.Key,
                    Status = best is null ? "немає в наявності" : "в наявності",
                    Shop = best?.Shop,
                    Price = best?.Price
                };
            })
            .ToList();

        string json = JsonSerializer.Serialize(report, _jsonOptions);

        try
        {
            await File.WriteAllTextAsync("cheapest_offers_report.json", json);
            Console.WriteLine("Звіт збережено у файл cheapest_offers_report.json");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не вдалося зберегти звіт: {ex.Message}");
        }

        return true;
    }

    static bool HasData()
    {
        if (_offers.Count > 0)
        {
            return true;
        }

        Console.WriteLine("Немає даних. Спочатку завантажте пропозиції (пункт 2 або 3).");
        return false;
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value)
                && value >= min
                && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }

    static decimal ReadDecimal(string prompt, decimal min = decimal.MinValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value)
                && value >= min)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть число не менше {min}.");
        }
    }
}