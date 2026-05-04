public class User : IEntity
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;

    public override string ToString()
    {
        return $"User(Id={Id}, Name={Name})";
    }
}
