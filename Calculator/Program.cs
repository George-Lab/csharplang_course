Console.WriteLine("=== Калькулятор ===");
Console.WriteLine("Введите 'q' для выхода.\n");

while (true)
{
    Console.Write("Введите первое число: ");
    var input = Console.ReadLine();
    if (input?.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) == true)
        break;

    if (!double.TryParse(input, out var a))
    {
        Console.WriteLine("Ошибка: некорректное число.\n");
        continue;
    }

    Console.Write("Введите операцию (+, -, *, /): ");
    input = Console.ReadLine();
    if (input?.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) == true)
        break;

    var op = input?.Trim();

    if (op is not ("+" or "-" or "*" or "/"))
    {
        Console.WriteLine("Ошибка: неизвестная операция.\n");
        continue;
    }

    Console.Write("Введите второе число: ");
    input = Console.ReadLine();
    if (input?.Trim().Equals("q", StringComparison.OrdinalIgnoreCase) == true)
        break;

    if (!double.TryParse(input, out var b))
    {
        Console.WriteLine("Ошибка: некорректное число.\n");
        continue;
    }

    if (op == "/" && b == 0)
    {
        Console.WriteLine("Ошибка: деление на ноль.\n");
        continue;
    }

    double result = op switch
    {
        "+" => a + b,
        "-" => a - b,
        "*" => a * b,
        "/" => a / b,
        _ => 0
    };

    Console.WriteLine($"Результат: {a} {op} {b} = {result}\n");
}
