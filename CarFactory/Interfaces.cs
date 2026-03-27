namespace task_2;

public interface IMechanical
{
    string GetTransmissionType();
}

public interface IAutomatic
{
    string GetTransmissionType();
}

public interface IElectric
{
    string GetEnergyType();
    int GetBatteryKWh();
}

public interface IGasoline
{
    string GetEngineType();
    double GetEngineVolume();
}

public interface ICar
{
    string GetBrand();
    string GetModel();
    int GetSeats();
    string GetDescription();
}
