using MachineStats.Web.Models;
using MathNet.Numerics.Statistics;

namespace MachineStats.Web.Services;

public sealed class MachineStatisticsCalculator : IMachineStatisticsCalculator
{
    public MachineHealthStats Calculate(MachineReadingSnapshot snapshot)
    {
        if (snapshot.Readings.Count == 0)
        {
            throw new ArgumentException("A machine snapshot must contain at least one reading.", nameof(snapshot));
        }

        var temperatures = snapshot.Readings.Select(reading => reading.TemperatureCelsius).ToArray();
        var vibrations = snapshot.Readings.Select(reading => reading.VibrationMillimetersPerSecond).ToArray();
        var energy = snapshot.Readings.Select(reading => reading.EnergyKilowatts).ToArray();
        var pressure = snapshot.Readings.Select(reading => reading.PressureBar).ToArray();

        var averageTemperature = Statistics.Mean(temperatures);
        var averageVibration = Statistics.Mean(vibrations);
        var peakVibration = vibrations.Max();

        return new MachineHealthStats
        {
            Machine = snapshot.Machine,
            SensorCount = snapshot.Readings.Count,
            AverageTemperatureCelsius = Math.Round(averageTemperature, 2),
            AverageVibrationMillimetersPerSecond = Math.Round(averageVibration, 2),
            PeakVibrationMillimetersPerSecond = Math.Round(peakVibration, 2),
            AverageEnergyKilowatts = Math.Round(Statistics.Mean(energy), 2),
            AveragePressureBar = Math.Round(Statistics.Mean(pressure), 2),
            TemperatureStandardDeviation = Math.Round(temperatures.StandardDeviation(), 2),
            LastSeenUtc = snapshot.Readings.Max(reading => reading.TimestampUtc),
            Status = DetermineStatus(averageTemperature, averageVibration, peakVibration)
        };
    }

    private static MachineStatus DetermineStatus(double averageTemperature, double averageVibration, double peakVibration)
    {
        if (averageTemperature >= 70 || peakVibration >= 7.5)
        {
            return MachineStatus.Critical;
        }

        if (averageTemperature >= 63 || averageVibration >= 4.8)
        {
            return MachineStatus.Watch;
        }

        return MachineStatus.Healthy;
    }
}
