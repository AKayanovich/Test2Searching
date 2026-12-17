using System.Globalization;

namespace Test2Searching;

static class ConsoleInput
{
    private const int PositiveMinimum = 1;
    private const int MaxValueMinimum = 0;
    public const int MaxValueLimit = 1_000_000_000;

    public static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                throw new EndOfStreamException();
            }

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= minimum
                && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Ошибка: введите целое число от {minimum} до {maximum}.");
        }
    }

    public static int ReadPositiveInt(string prompt)
    {
        return ReadInt(prompt, PositiveMinimum, int.MaxValue);
    }

    public static int ReadMaxValue(string prompt)
    {
        return ReadInt(prompt, MaxValueMinimum, MaxValueLimit);
    }

    public static string ReadNonEmptyLine(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                throw new EndOfStreamException();
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Ошибка: строка не должна быть пустой.");
        }
    }
}
