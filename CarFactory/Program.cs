namespace task_2;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== System for Car Descriptions ===\n");
        Console.WriteLine($"Available Brands: {CarFactory.GetAvailableBrands()}\n");

        while (true)
        {
            Console.Write("Enter car brand or 'done' to stop: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            if (input.Equals("done", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Program completed.");
                break;
            }

            ICar? car = CarFactory.TryCreateCarByBrand(input);

            if (car != null)
            {
                Console.WriteLine(car.GetDescription());
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine($"Warning: Brand '{input}' not found.");
                Console.WriteLine($"Available brands: {CarFactory.GetAvailableBrands()}\n");
            }
        }
    }
}
