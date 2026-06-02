using FluentAssertions;
using MachineStats.Web.Models;
using MachineStats.Web.Services;

namespace MachineStats.Web.Tests;

public sealed class SensorCsvExporterTests
{
    [Fact]
    public void Export_writes_header_and_sensor_values()
    {
        var readings = new[]
        {
            new SensorReading("CNC-1", DateTimeOffset.Parse("2026-01-01T12:00:00Z"), 59.5, 3.2, 41.7, 4.9)
        };

        var exporter = new SensorCsvExporter();

        var csv = exporter.Export(readings);

        csv.Should().Contain("MachineId");
        csv.Should().Contain("CNC-1");
        csv.Should().Contain("59.5");
    }
}
