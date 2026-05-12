namespace TaskHub;

public interface IRepository<T>
{
    void Add(T item);
    bool Update(T item);
    bool Remove(int id);
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
}
