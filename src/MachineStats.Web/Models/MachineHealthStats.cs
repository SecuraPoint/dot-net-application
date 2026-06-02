namespace MachineStats.Web.Models;

public sealed class MachineHealthStats
{
    public required Machine Machine { get; init; }
    public required int SensorCount { get; init; }
    public required double AverageTemperatureCelsius { get; init; }
    public required double AverageVibrationMillimetersPerSecond { get; init; }
    public required double PeakVibrationMillimetersPerSecond { get; init; }
    public required double AverageEnergyKilowatts { get; init; }
    public required double AveragePressureBar { get; init; }
    public required double TemperatureStandardDeviation { get; init; }
    public required DateTimeOffset LastSeenUtc { get; init; }
    public required MachineStatus Status { get; init; }
}
