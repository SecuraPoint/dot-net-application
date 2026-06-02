using FluentAssertions;
using MachineStats.Web.Models;
using MachineStats.Web.Services;

namespace MachineStats.Web.Tests;

public sealed class MachineStatisticsCalculatorTests
{
    [Fact]
    public void Calculate_returns_expected_averages_and_status()
    {
        var machine = new Machine("CNC-TEST", "Test Mill", "Line T", "Lab", "TestCo", 2024);
        var now = DateTimeOffset.UtcNow;
        var readings = new[]
        {
            new SensorReading(machine.Id, now.AddMinutes(-10), 60, 3.0, 42, 5.0),
            new SensorReading(machine.Id, now.AddMinutes(-5), 64, 4.0, 44, 5.2),
            new SensorReading(machine.Id, now, 62, 4.5, 46, 5.4)
        };

        var snapshot = new MachineReadingSnapshot(machine, readings);
        var calculator = new MachineStatisticsCalculator();

        var result = calculator.Calculate(snapshot);

        result.AverageTemperatureCelsius.Should().Be(62);
        result.AverageVibrationMillimetersPerSecond.Should().Be(3.83);
        result.AverageEnergyKilowatts.Should().Be(44);
        result.Status.Should().Be(MachineStatus.Healthy);
    }

    [Fact]
    public void Calculate_marks_high_vibration_as_critical()
    {
        var machine = new Machine("PRESS-TEST", "Test Press", "Line P", "Lab", "TestCo", 2024);
        var now = DateTimeOffset.UtcNow;
        var readings = new[]
        {
            new SensorReading(machine.Id, now.AddMinutes(-10), 61, 3.5, 42, 5.0),
            new SensorReading(machine.Id, now.AddMinutes(-5), 62, 7.8, 44, 5.2)
        };

        var snapshot = new MachineReadingSnapshot(machine, readings);
        var calculator = new MachineStatisticsCalculator();

        var result = calculator.Calculate(snapshot);

        result.Status.Should().Be(MachineStatus.Critical);
    }
}
