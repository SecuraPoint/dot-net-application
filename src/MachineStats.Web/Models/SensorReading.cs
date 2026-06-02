namespace MachineStats.Web.Models;

public sealed record SensorReading(
    string MachineId,
    DateTimeOffset TimestampUtc,
    double TemperatureCelsius,
    double VibrationMillimetersPerSecond,
    double EnergyKilowatts,
    double PressureBar);
