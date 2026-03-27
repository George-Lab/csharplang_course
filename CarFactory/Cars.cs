namespace task_2;

public class Tesla : ACar, IElectric, IAutomatic
{
    private int _batteryKWh;

    public Tesla() : base("Tesla", "Model S", 5, "White")
    {
        _batteryKWh = 100;
    }

    public string GetEnergyType()
    {
        return "electric energy";
    }

    public int GetBatteryKWh()
    {
        return _batteryKWh;
    }

    public string GetTransmissionType()
    {
        return "automatic transmission";
    }

    public override string GetDescription()
    {
        return BuildDescription(
            "electric car",
            GetTransmissionType(),
            "Android on board"
        );
    }
}

public class NissanLeaf : ACar, IElectric, IAutomatic
{
    private int _batteryKWh;

    public NissanLeaf() : base("Nissan", "Leaf", 5, "Silver")
    {
        _batteryKWh = 62;
    }

    public string GetEnergyType()
    {
        return "electric energy";
    }

    public int GetBatteryKWh()
    {
        return _batteryKWh;
    }

    public string GetTransmissionType()
    {
        return "automatic transmission";
    }

    public override string GetDescription()
    {
        return BuildDescription(
            "eco-electric car",
            GetTransmissionType(),
            "economic energy consumption"
        );
    }
}

public class BmwManual : ACar, IGasoline, IMechanical
{
    private double _engineVolume;

    public BmwManual() : base("BMW", "320i", 5, "Black")
    {
        _engineVolume = 2.0;
    }

    public string GetEngineType()
    {
        return "gasoline engine";
    }

    public double GetEngineVolume()
    {
        return _engineVolume;
    }

    public string GetTransmissionType()
    {
        return "mechanical transmission";
    }

    public override string GetDescription()
    {
        return BuildDescription(
            "sports car",
            GetTransmissionType(),
            "engine volume 2.0 L"
        );
    }
}

public class ToyotaCamry : ACar, IGasoline, IAutomatic
{
    private double _engineVolume;

    public ToyotaCamry() : base("Toyota", "Camry", 5, "Blue")
    {
        _engineVolume = 2.5;
    }

    public string GetEngineType()
    {
        return "gasoline engine";
    }

    public double GetEngineVolume()
    {
        return _engineVolume;
    }

    public string GetTransmissionType()
    {
        return "automatic transmission";
    }

    public override string GetDescription()
    {
        return BuildDescription(
            "reliable family car",
            GetTransmissionType(),
            "engine volume 2.5 L"
        );
    }
}

public class MercedesBenz : ACar, IGasoline, IAutomatic
{
    private double _engineVolume;

    public MercedesBenz() : base("Mercedes-Benz", "C-Class", 5, "Red")
    {
        _engineVolume = 2.0;
    }

    public string GetEngineType()
    {
        return "gasoline engine";
    }

    public double GetEngineVolume()
    {
        return _engineVolume;
    }

    public string GetTransmissionType()
    {
        return "automatic transmission";
    }

    public override string GetDescription()
    {
        return BuildDescription(
            "premium-class car",
            GetTransmissionType(),
            "luxurious interior"
        );
    }
}

public class LadaVesta : ACar, IGasoline, IMechanical
{
    private double _engineVolume;

    public LadaVesta() : base("Lada", "Vesta", 5, "Green")
    {
        _engineVolume = 1.6;
    }

    public string GetEngineType()
    {
        return "gasoline engine";
    }

    public double GetEngineVolume()
    {
        return _engineVolume;
    }

    public string GetTransmissionType()
    {
        return "mechanical transmission";
    }

    public override string GetDescription()
    {
        return BuildDescription(
            "reliable domestic car",
            GetTransmissionType(),
            "economic fuel consumption"
        );
    }
}
