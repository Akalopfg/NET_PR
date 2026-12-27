using System.Globalization;
using System.Text;

class InvalidDimensionException : Exception
{
    public InvalidDimensionException() { }
    public InvalidDimensionException(string message) : base(message) { }
    public InvalidDimensionException(string message, Exception inner) : base(message, inner) { }
}

abstract class Shape : IComparable<Shape>
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Назва фігури не може бути порожньою.")
            : value;
    }

    protected Shape(string name)
    {
        Name = name;
    }

    public abstract double GetArea();

    public virtual double GetPerimeter() => 0;

    public virtual void PrintInfo()
    {
        Console.WriteLine($"{Name} | Площа: {GetArea():F2} | Периметр: {GetPerimeter():F2}");
    }

    public int CompareTo(Shape? other)
    {
        if (other is null)
        {
            return 1;
        }
        return GetArea().CompareTo(other.GetArea());
    }
}

class Circle : Shape
{
    private double _radius;

    public double Radius
    {
        get => _radius;
        set => _radius = value > 0
            ? value
            : throw new InvalidDimensionException("Радіус кола має бути більшим за 0.");
    }

    public Circle(double radius) : base("Коло")
    {
        Radius = radius;
    }

    public override double GetArea() => Math.PI * Radius * Radius;

    public override double GetPerimeter() => 2 * Math.PI * Radius;

    public override void PrintInfo()
    {
        Console.WriteLine($"{Name} (R = {Radius:F2}) | Площа: {GetArea():F2} | Периметр: {GetPerimeter():F2}");
    }
}

class Rectangle : Shape
{
    private double _width;
    private double _height;

    public double Width
    {
        get => _width;
        set => _width = value > 0
            ? value
            : throw new InvalidDimensionException("Ширина прямокутника має бути більшою за 0.");
    }

    public double Height
    {
        get => _height;
        set => _height = value > 0
            ? value
            : throw new InvalidDimensionException("Висота прямокутника має бути більшою за 0.");
    }

    public Rectangle(double width, double height) : base("Прямокутник")
    {
        Width = width;
        Height = height;
    }

    public override double GetArea() => Width * Height;

    public override double GetPerimeter() => 2 * (Width + Height);

    public override void PrintInfo()
    {
        Console.WriteLine($"{Name} ({Width:F2} x {Height:F2}) | Площа: {GetArea():F2} | Периметр: {GetPerimeter():F2}");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<Shape> shapes = new()
        {
            new Circle(5),
            new Rectangle(4, 6),
            new Circle(2.5),
            new Rectangle(3, 8)
        };

        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 1, 5);

            isRunning = choice switch
            {
                1 => false,
                2 => HandleAddShape(shapes),
                3 => HandleShowAll(shapes),
                4 => HandleSortByArea(shapes),
                5 => HandleShowTotals(shapes),
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n=== Геометричні фігури ===");
        Console.WriteLine("1. Вихід");
        Console.WriteLine("2. Додати фігуру");
        Console.WriteLine("3. Показати всі фігури");
        Console.WriteLine("4. Відсортувати фігури за площею та показати результат");
        Console.WriteLine("5. Показати сумарну площу та периметр колекції");
    }

    static bool HandleAddShape(List<Shape> shapes)
    {
        Console.WriteLine("Оберіть тип фігури:");
        Console.WriteLine("1. Коло");
        Console.WriteLine("2. Прямокутник");
        int type = ReadInt("Тип: ", 1, 2);

        try
        {
            if (type == 1)
            {
                double radius = ReadDouble("Введіть радіус: ");
                shapes.Add(new Circle(radius));
                Console.WriteLine("Коло успішно додано.");
            }
            else
            {
                double width = ReadDouble("Введіть ширину: ");
                double height = ReadDouble("Введіть висоту: ");
                shapes.Add(new Rectangle(width, height));
                Console.WriteLine("Прямокутник успішно додано.");
            }
        }
        catch (InvalidDimensionException ex)
        {
            Console.WriteLine($"Помилка розмірів: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка аргументу: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непередбачена помилка: {ex.Message}");
        }

        return true;
    }

    static bool HandleShowAll(List<Shape> shapes)
    {
        if (shapes.Count == 0)
        {
            Console.WriteLine("Колекція порожня.");
            return true;
        }

        Console.WriteLine("Список фігур:");
        foreach (Shape shape in shapes)
        {
            shape.PrintInfo();
        }

        return true;
    }

    static bool HandleSortByArea(List<Shape> shapes)
    {
        if (shapes.Count == 0)
        {
            Console.WriteLine("Колекція порожня.");
            return true;
        }

        shapes.Sort();
        Console.WriteLine("Фігури, відсортовані за зростанням площі:");
        foreach (Shape shape in shapes)
        {
            shape.PrintInfo();
        }

        return true;
    }

    static bool HandleShowTotals(List<Shape> shapes)
    {
        if (shapes.Count == 0)
        {
            Console.WriteLine("Колекція порожня.");
            return true;
        }

        double totalArea = 0;
        double totalPerimeter = 0;

        foreach (Shape shape in shapes)
        {
            totalArea += shape.GetArea();
            totalPerimeter += shape.GetPerimeter();
        }

        Console.WriteLine($"Кількість фігур: {shapes.Count}");
        Console.WriteLine($"Сумарна площа: {totalArea:F2}");
        Console.WriteLine($"Сумарний периметр: {totalPerimeter:F2}");
        return true;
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

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value))
            {
                return value;
            }

            Console.WriteLine("Некоректне значення. Введіть число.");
        }
    }
}