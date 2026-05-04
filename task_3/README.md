# HW 3

### Задача 1. Обобщенный репозиторий

- интерфейс IEntity
- класс Repository<T> where T : IEntity

Операции:
- Add(T item)
- Remove(int id)
- GetById(int id)
- GetAll()
- Find(Predicate<T> predicate)
- Count

### Задача 2. Generic-методы для коллекций

Статический класс CollectionUtils без LINQ:
- Distinct<T>(List<T> source)
- GroupBy<TValue, TKey>(List<TValue> source, Func<TValue, TKey> keySelector)
- Merge<TKey, TValue>(Dictionary<TKey, TValue> first, Dictionary<TKey, TValue> second, Func<TValue, TValue, TValue> conflictResolver)
- MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)

Проверки есть в Main


## Запуск
```shell
dotnet run --project .\task_3\task_3.csproj
```
