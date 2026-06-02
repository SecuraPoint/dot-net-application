namespace MachineStats.Web.Models;

public sealed class MachineCardViewModel
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string ProductionLine { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string Manufacturer { get; init; } = string.Empty;
    public int InstalledYear { get; init; }
    public int SensorCount { get; init; }
    public double AverageTemperatureCelsius { get; init; }
    public double AverageVibrationMillimetersPerSecond { get; init; }
    public double PeakVibrationMillimetersPerSecond { get; init; }
    public double AverageEnergyKilowatts { get; init; }
    public double AveragePressureBar { get; init; }
    public double TemperatureStandardDeviation { get; init; }
    public string Status { get; init; } = string.Empty;
    public string LastSeenHumanized { get; set; } = string.Empty;
}
