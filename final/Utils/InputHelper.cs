namespace TaskHub;

public static class InputHelper
{
    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Value is required.");
        }
    }

    public static string? ReadOptional(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out var value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Enter a number between {min} and {max}.");
        }
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (DateTime.TryParse(input, out var value))
            {
                return value;
            }

            Console.WriteLine("Enter a valid date, e.g. 2026-05-12.");
        }
    }

    public static TEnum ReadEnum<TEnum>(string prompt) where TEnum : struct, Enum
    {
        while (true)
        {
            PrintEnumOptions<TEnum>(prompt);
            Console.Write("Choose: ");
            var input = Console.ReadLine();

            if (TryParseEnum(input, out TEnum value))
            {
                return value;
            }

            Console.WriteLine("Invalid choice.");
        }
    }

    public static TEnum? ReadOptionalEnum<TEnum>(string prompt) where TEnum : struct, Enum
    {
        while (true)
        {
            PrintEnumOptions<TEnum>(prompt);
            Console.Write("Choose (Enter to keep): ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            if (TryParseEnum(input, out TEnum value))
            {
                return value;
            }

            Console.WriteLine("Invalid choice.");
        }
    }

    private static void PrintEnumOptions<TEnum>(string prompt) where TEnum : struct, Enum
    {
        Console.WriteLine(prompt);
        var values = Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToArray();
        for (var i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {values[i]}");
        }
    }

    private static bool TryParseEnum<TEnum>(string? input, out TEnum value) where TEnum : struct, Enum
    {
        if (int.TryParse(input, out var index))
        {
            var values = Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToArray();
            if (index >= 1 && index <= values.Length)
            {
                value = values[index - 1];
                return true;
            }
        }

        return Enum.TryParse(input, true, out value);
    }
}
