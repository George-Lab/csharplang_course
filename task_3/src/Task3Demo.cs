using System;
using System.Collections.Generic;

public static class Task3Demo
{
    public static void Run()
    {
        RunTask1Demo();
        Console.WriteLine();
        RunTask2Demo();
    }

    private static void RunTask1Demo()
    {
        Console.WriteLine("=== Task 1: Repository<T> ===");

        var productRepository = new Repository<Product>();
        productRepository.Add(new Product { Id = 1, Name = "Laptop", Price = 1200m });
        productRepository.Add(new Product { Id = 2, Name = "Mouse", Price = 30m });
        productRepository.Add(new Product { Id = 3, Name = "Phone", Price = 1500m });

        var userRepository = new Repository<User>();
        userRepository.Add(new User { Id = 1, Name = "Alice" });
        userRepository.Add(new User { Id = 2, Name = "Bob" });

        var productById = productRepository.GetById(2);
        Console.WriteLine($"Product by Id=2: {productById}");

        var expensiveProducts = productRepository.Find(p => p.Price > 1000m);
        Console.WriteLine("Products with Price > 1000:");
        PrintList(expensiveProducts);

        try
        {
            productRepository.Add(new Product { Id = 1, Name = "Duplicate", Price = 999m });
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Duplicate add handled: {ex.Message}");
        }

        Console.WriteLine($"Products count: {productRepository.Count}");
        Console.WriteLine($"Users count: {userRepository.Count}");

        var removed = productRepository.Remove(2);
        Console.WriteLine($"Removed product with Id=2: {removed}");

        Console.WriteLine("All products after removal:");
        PrintList(productRepository.GetAll());
    }

    private static void RunTask2Demo()
    {
        Console.WriteLine("=== Task 2: CollectionUtils ===");

        var ints = new List<int> { 1, 2, 2, 3, 1, 4, 4, 5 };
        var distinctInts = CollectionUtils.Distinct(ints);
        Console.WriteLine("Distinct ints:");
        PrintList(distinctInts);

        var strings = new List<string> { "apple", "pear", "apple", "banana", "pear" };
        var distinctStrings = CollectionUtils.Distinct(strings);
        Console.WriteLine("Distinct strings:");
        PrintList(distinctStrings);

        var words = new List<string> { "cat", "house", "sun", "book", "notebook", "pen" };
        var groupedByLength = CollectionUtils.GroupBy(words, w => w.Length);
        Console.WriteLine("GroupBy word length:");
        foreach (var pair in groupedByLength)
        {
            Console.Write($"Length {pair.Key}: ");
            PrintListInline(pair.Value);
        }

        var wordCountA = new Dictionary<string, int>
        {
            ["hello"] = 2,
            ["world"] = 1,
            ["code"] = 3
        };

        var wordCountB = new Dictionary<string, int>
        {
            ["world"] = 4,
            ["code"] = 1,
            ["csharp"] = 2
        };

        var merged = CollectionUtils.Merge(wordCountA, wordCountB, (a, b) => a + b);
        Console.WriteLine("Merged dictionaries (sum resolver):");
        foreach (var pair in merged)
        {
            Console.WriteLine($"{pair.Key} -> {pair.Value}");
        }

        var products = new List<Product>
        {
            new Product { Id = 10, Name = "Keyboard", Price = 80m },
            new Product { Id = 11, Name = "Monitor", Price = 350m },
            new Product { Id = 12, Name = "Server", Price = 2500m }
        };

        var mostExpensive = CollectionUtils.MaxBy(products, p => p.Price);
        Console.WriteLine($"Most expensive product: {mostExpensive}");
    }

    private static void PrintList<T>(IReadOnlyList<T> items)
    {
        foreach (var item in items)
        {
            Console.WriteLine($"- {item}");
        }
    }

    private static void PrintListInline<T>(IReadOnlyList<T> items)
    {
        for (var i = 0; i < items.Count; i++)
        {
            Console.Write(items[i]);
            if (i < items.Count - 1)
            {
                Console.Write(", ");
            }
        }

        Console.WriteLine();
    }
}
