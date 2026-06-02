namespace MachineStats.Web.Models;

public sealed class DashboardViewModel
{
    public int Hours { get; init; }
    public int MachineCount { get; init; }
    public int TotalSensorReadings { get; init; }
    public double FleetAverageTemperatureCelsius { get; init; }
    public double FleetAverageVibrationMillimetersPerSecond { get; init; }
    public double FleetAverageEnergyKilowatts { get; init; }
    public string GeneratedAtHumanized { get; init; } = string.Empty;
    public IReadOnlyList<MachineCardViewModel> Machines { get; init; } = Array.Empty<MachineCardViewModel>();
    public string CsvPreview { get; init; } = string.Empty;
    public string? Warning { get; init; }

    public static DashboardViewModel Empty(string? warning = null) => new()
    {
        Hours = 24,
        Warning = warning,
        Machines = Array.Empty<MachineCardViewModel>()
    };
}
