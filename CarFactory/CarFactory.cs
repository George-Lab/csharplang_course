namespace task_2;

public enum CarType
{
    Tesla,
    NissanLeaf,
    BmwManual,
    ToyotaCamry,
    MercedesBenz,
    LadaVesta
}

public class CarFactory
{
    public static ICar CreateCar(CarType carType)
    {
        return carType switch
        {
            CarType.Tesla => new Tesla(),
            CarType.NissanLeaf => new NissanLeaf(),
            CarType.BmwManual => new BmwManual(),
            CarType.ToyotaCamry => new ToyotaCamry(),
            CarType.MercedesBenz => new MercedesBenz(),
            CarType.LadaVesta => new LadaVesta(),
            _ => throw new ArgumentException($"Unknown car type: {carType}")
        };
    }

    public static ICar? TryCreateCarByBrand(string brandName)
    {
        return brandName.ToLower() switch
        {
            "tesla" => new Tesla(),
            "nissan" => new NissanLeaf(),
            "bmw" => new BmwManual(),
            "toyota" => new ToyotaCamry(),
            "mercedes" or "mercedes-benz" => new MercedesBenz(),
            "lada" => new LadaVesta(),
            _ => null
        };
    }

    public static string GetAvailableBrands()
    {
        return "Tesla, Nissan, BMW, Toyota, Mercedes, Lada";
    }
}
