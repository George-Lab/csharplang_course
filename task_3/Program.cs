using System;
using System.Collections.Generic;

public interface IEntity
{
    int Id { get; }
}

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _items = new();

    public int Count => _items.Count;

    public void Add(T item)
    {
        if (_items.ContainsKey(item.Id))
        {
            throw new InvalidOperationException($"Entity with Id {item.Id} already exists.");
        }

        _items[item.Id] = item;
    }

    public bool Remove(int id)
    {
        return _items.Remove(id);
    }

    public T? GetById(int id)
    {
        return _items.TryGetValue(id, out var item) ? item : default;
    }

    public IReadOnlyList<T> GetAll()
    {
        var result = new List<T>(_items.Count);

        foreach (var item in _items.Values)
        {
            result.Add(item);
        }

        return result;
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        var result = new List<T>();

        foreach (var item in _items.Values)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }

        return result;
    }
}

public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        var seen = new HashSet<T>();
        var result = new List<T>();

        foreach (var item in source)
        {
            if (seen.Add(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        var result = new Dictionary<TKey, List<TValue>>();

        foreach (var item in source)
        {
            var key = keySelector(item);

            if (!result.TryGetValue(key, out var group))
            {
                group = new List<TValue>();
                result[key] = group;
            }

            group.Add(item);
        }

        return result;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        var result = new Dictionary<TKey, TValue>();

        foreach (var pair in first)
        {
            result[pair.Key] = pair.Value;
        }

        foreach (var pair in second)
        {
            if (result.TryGetValue(pair.Key, out var existing))
            {
                result[pair.Key] = conflictResolver(existing, pair.Value);
            }
            else
            {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source.Count == 0)
        {
            throw new InvalidOperationException("Collection is empty.");
        }

        var maxItem = source[0];
        var maxKey = selector(maxItem);

        for (var i = 1; i < source.Count; i++)
        {
            var currentItem = source[i];
            var currentKey = selector(currentItem);

            if (currentKey.CompareTo(maxKey) > 0)
            {
                maxKey = currentKey;
                maxItem = currentItem;
            }
        }

        return maxItem;
    }
}

public class Product : IEntity
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }

    public override string ToString()
    {
        return $"Product(Id={Id}, Name={Name}, Price={Price})";
    }
}

public class User : IEntity
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;

    public override string ToString()
    {
        return $"User(Id={Id}, Name={Name})";
    }
}

public static class Program
{
    public static void Main()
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
