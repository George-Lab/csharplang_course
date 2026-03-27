namespace task_2;

public abstract class ACar : ICar
{
    protected string Brand { get; set; }
    protected string Model { get; set; }
    protected int Seats { get; set; }
    protected string Color { get; set; }

    protected ACar(string brand, string model, int seats, string color)
    {
        Brand = brand;
        Model = model;
        Seats = seats;
        Color = color;
    }

    public string GetBrand()
    {
        return Brand;
    }

    public string GetModel()
    {
        return Model;
    }

    public int GetSeats()
    {
        return Seats;
    }

    public virtual string GetDescription()
    {
        return $"{Brand}: {Model}";
    }

    protected string BuildDescription(string carType, string transmission, string features)
    {
        return $"\"{Brand}: {carType} with {transmission}, {Seats} seats, {features}\"";
    }
}
