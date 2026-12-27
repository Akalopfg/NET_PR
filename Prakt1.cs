using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        int[] scores = { 85, 94, 62, 75, 48, 90, 77 };

        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 1, 8);

            isRunning = choice switch
            {
                1 => false,
                2 => HandleAddScore(ref scores),
                3 => HandleShowAll(scores),
                4 => HandleShowAverage(scores),
                5 => HandleShowMinMax(scores),
                6 => HandleShowDistribution(scores),
                7 => HandleGenerateRandom(ref scores),
                8 => HandleClearScores(ref scores),
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n=== Статистика результатів тестування ===");
        Console.WriteLine("1. Вихід");
        Console.WriteLine("2. Додати результат");
        Console.WriteLine("3. Показати всі результати");
        Console.WriteLine("4. Показати середній бал");
        Console.WriteLine("5. Показати найвищий і найнижчий бал");
        Console.WriteLine("6. Показати розподіл за категоріями");
        Console.WriteLine("7. Згенерувати випадкові результати (з очищенням)");
        Console.WriteLine("8. Очистити масив");
    }


    static bool HandleAddScore(ref int[] scores)
    {
        int newScore = ReadInt("Введіть бал (0-100): ", 0, 100);
        Array.Resize(ref scores, scores.Length + 1);
        scores[^1] = newScore;
        Console.WriteLine($"Додано результат: {newScore}. Усього записів: {scores.Length}.");
        return true;
    }

    static bool HandleShowAll(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        Console.WriteLine("Усі результати:");
        for (int i = 0; i < scores.Length; i++)
        {
            Console.WriteLine($"  [{i}] -> {scores[i]} ({ClassifyScore(scores[i])})");
        }
        return true;
    }

    static bool HandleShowAverage(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        double average = CalculateAverage(scores);
        Console.WriteLine($"Середній бал: {average:F2}");
        return true;
    }

    static bool HandleShowMinMax(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        int maxIndex = FindMaxIndex(scores);
        int minIndex = FindMinIndex(scores);

        Console.WriteLine($"Найвищий бал: {scores[maxIndex]} (позиція {maxIndex})");
        Console.WriteLine($"Найнижчий бал: {scores[minIndex]} (позиція {minIndex})");
        return true;
    }

    static bool HandleShowDistribution(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        int excellent = 0;
        int good = 0;
        int satisfactory = 0;
        int unsatisfactory = 0;

        foreach (int score in scores)
        {
            switch (ClassifyScore(score))
            {
                case "відмінно":
                    excellent++;
                    break;
                case "добре":
                    good++;
                    break;
                case "задовільно":
                    satisfactory++;
                    break;
                default:
                    unsatisfactory++;
                    break;
            }
        }

        Console.WriteLine("Розподіл за категоріями:");
        Console.WriteLine($"  відмінно (90+):      {excellent}");
        Console.WriteLine($"  добре (75-89):        {good}");
        Console.WriteLine($"  задовільно (60-74):   {satisfactory}");
        Console.WriteLine($"  незадовільно (<60):   {unsatisfactory}");
        return true;
    }

    static bool HandleGenerateRandom(ref int[] scores)
    {
        int count = ReadInt("Скільки результатів згенерувати (0-100): ", 0, 100);

        scores = Array.Empty<int>();
        scores = GenerateRandomScores(count);

        Console.WriteLine(count == 0
            ? "Попередній масив очищено, згенеровано 0 елементів."
            : $"Масив оновлено. Згенеровано елементів: {scores.Length}.");
        return true;
    }

    static bool HandleClearScores(ref int[] scores)
    {
        scores = Array.Empty<int>();
        Console.WriteLine("Масив очищено (елементів: 0).");
        return true;
    }


    static int[] GenerateRandomScores(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<int>();
        }

        int[] generated = new int[count];
        for (int i = 0; i < count; i++)
        {
            generated[i] = Random.Shared.Next(0, 101);
        }
        return generated;
    }

    static double CalculateAverage(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        int sum = 0;
        foreach (int v in values)
        {
            sum += v;
        }

        return (double)sum / values.Length;
    }

    static int FindMaxIndex(int[] values)
    {
        int maxIndex = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > values[maxIndex])
            {
                maxIndex = i;
            }
        }
        return maxIndex;
    }

    static int FindMinIndex(int[] values)
    {
        int minIndex = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < values[minIndex])
            {
                minIndex = i;
            }
        }
        return minIndex;
    }

    static string ClassifyScore(int score) => score switch
    {
        >= 90 => "відмінно",
        >= 75 => "добре",
        >= 60 => "задовільно",
        _ => "незадовільно"
    };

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
}