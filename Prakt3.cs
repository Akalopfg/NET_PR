using System.Globalization;
using System.Text;

interface IPriced
{
    string Name { get; }
    decimal Price { get; }
}

class Product : IPriced
{
    private string _name = string.Empty;
    private decimal _price;

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Назва товару не може бути порожньою.")
            : value.Trim();
    }

    public decimal Price
    {
        get => _price;
        set => _price = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Ціна не може бути від'ємною.");
    }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}

class TotalChangedEventArgs : EventArgs
{
    public decimal OldTotal { get; }
    public decimal NewTotal { get; }

    public TotalChangedEventArgs(decimal oldTotal, decimal newTotal)
    {
        OldTotal = oldTotal;
        NewTotal = newTotal;
    }
}

class Cart<T> where T : IPriced
{
    private readonly List<T> _items = new();
    private Func<decimal, decimal>? _discountRule;

    public event EventHandler<TotalChangedEventArgs>? TotalChanged;

    public int Count => _items.Count;

    public void Add(T item)
    {
        decimal oldTotal = GetTotal();
        _items.Add(item);
        decimal newTotal = GetTotal();
        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
    }

    public bool Remove(string name)
    {
        decimal oldTotal = GetTotal();
        int index = _items.FindIndex(item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            return false;
        }

        _items.RemoveAt(index);
        decimal newTotal = GetTotal();
        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
        return true;
    }

    public decimal GetSubtotal()
    {
        decimal sum = 0;
        foreach (T item in _items)
        {
            sum += item.Price;
        }
        return sum;
    }

    public decimal GetTotal()
    {
        decimal subtotal = GetSubtotal();
        return _discountRule?.Invoke(subtotal) ?? subtotal;
    }

    public void ForEach(Action<T> action)
    {
        foreach (T item in _items)
        {
            action(item);
        }
    }

    public void SetDiscount(Func<decimal, decimal>? discount)
    {
        decimal oldTotal = GetTotal();
        _discountRule = discount;
        decimal newTotal = GetTotal();
        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
    }

    protected virtual void OnTotalChanged(TotalChangedEventArgs e)
    {
        TotalChanged?.Invoke(this, e);
    }
}

class Program
{
    private const decimal FreeShippingThreshold = 1000m;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var cart = new Cart<Product>();
        cart.Add(new Product("Мишка", 450m));
        cart.Add(new Product("Клавіатура", 900m));

        cart.TotalChanged += PrintTotalChanged;
        cart.TotalChanged += (sender, e) => Console.WriteLine(
            e.NewTotal >= FreeShippingThreshold
                ? "Доставка безкоштовна!"
                : $"До безкоштовної доставки залишилось: {FreeShippingThreshold - e.NewTotal:F2} грн");

        var promoCodes = new Dictionary<string, Func<decimal, decimal>>(StringComparer.OrdinalIgnoreCase)
        {
            ["SALE10"] = total => total * 0.9m,
            ["MINUS100"] = total => Math.Max(total - 100m, 0m),
            ["BIG20"] = total => total >= 2000m ? total * 0.8m : total
        };

        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 1, 6);

            isRunning = choice switch
            {
                1 => false,
                2 => HandleAddProduct(cart),
                3 => HandleRemoveProduct(cart),
                4 => HandleShowCart(cart),
                5 => HandleApplyPromo(cart, promoCodes),
                6 => HandleClearPromo(cart),
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n=== Кошик інтернет-магазину ===");
        Console.WriteLine("1. Вихід");
        Console.WriteLine("2. Додати товар");
        Console.WriteLine("3. Прибрати товар");
        Console.WriteLine("4. Показати кошик");
        Console.WriteLine("5. Ввести промокод");
        Console.WriteLine("6. Скасувати промокод");
    }

    static void PrintTotalChanged(object? sender, TotalChangedEventArgs e)
    {
        Console.WriteLine($"[Подія] Сума змінилася: {e.OldTotal:F2} -> {e.NewTotal:F2} грн");
    }

    static bool HandleAddProduct(Cart<Product> cart)
    {
        string name = ReadNonEmpty("Назва товару: ");
        decimal price = ReadDecimal("Ціна (грн): ", 0m);
        cart.Add(new Product(name, price));
        return true;
    }

    static bool HandleRemoveProduct(Cart<Product> cart)
    {
        string name = ReadNonEmpty("Назва товару для видалення: ");
        bool removed = cart.Remove(name);
        Console.WriteLine(removed ? "Товар видалено." : "Товар не знайдено.");
        return true;
    }

    static bool HandleShowCart(Cart<Product> cart)
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Кошик порожній.");
            return true;
        }

        Console.WriteLine("Товари в кошику:");
        cart.ForEach(p => Console.WriteLine($"  - {p.Name}: {p.Price:F2} грн"));
        Console.WriteLine($"Проміжна сума: {cart.GetSubtotal():F2} грн");
        Console.WriteLine($"До сплати: {cart.GetTotal():F2} грн");
        return true;
    }

    static bool HandleApplyPromo(Cart<Product> cart, Dictionary<string, Func<decimal, decimal>> promoCodes)
    {
        Console.WriteLine("Доступні промокоди: SALE10, MINUS100, BIG20, CUSTOM");
        string code = ReadNonEmpty("Введіть промокод: ");

        if (code.Equals("CUSTOM", StringComparison.OrdinalIgnoreCase))
        {
            int percent = ReadInt("Введіть відсоток знижки (1-70): ", 1, 70);
            decimal factor = 1m - percent / 100m;
            cart.SetDiscount(total => total * factor);
            return true;
        }

        if (promoCodes.TryGetValue(code, out var rule))
        {
            cart.SetDiscount(rule);
        }
        else
        {
            Console.WriteLine("Невідомий промокод.");
        }

        return true;
    }

    static bool HandleClearPromo(Cart<Product> cart)
    {
        cart.SetDiscount(null);
        Console.WriteLine("Промокод скасовано.");
        return true;
    }

    static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }
            Console.WriteLine("Значення не може бути порожнім.");
        }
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