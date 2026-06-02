using AutoMapper;
using Humanizer;
using MachineStats.Web.Models;
using NodaTime;

namespace MachineStats.Web.Services;

public sealed class MachineDashboardService : IMachineDashboardService
{
    private readonly ISensorReadingProvider _sensorReadingProvider;
    private readonly IMachineStatisticsCalculator _calculator;
    private readonly ISensorCsvExporter _csvExporter;
    private readonly IMapper _mapper;
    private readonly IClock _clock;

    public MachineDashboardService(
        ISensorReadingProvider sensorReadingProvider,
        IMachineStatisticsCalculator calculator,
        ISensorCsvExporter csvExporter,
        IMapper mapper,
        IClock clock)
    {
        _sensorReadingProvider = sensorReadingProvider;
        _calculator = calculator;
        _csvExporter = csvExporter;
        _mapper = mapper;
        _clock = clock;
    }

    public async Task<DashboardViewModel> BuildAsync(int hours, string? warning, CancellationToken cancellationToken)
    {
        var snapshots = await _sensorReadingProvider.GetLatestAsync(hours, cancellationToken);
        var statistics = snapshots.Select(_calculator.Calculate).ToList();
        var now = _clock.GetCurrentInstant().ToDateTimeOffset();

        var cards = statistics.Select(statistic =>
        {
            var card = _mapper.Map<MachineCardViewModel>(statistic);
            card.LastSeenHumanized = (now - statistic.LastSeenUtc).Humanize(precision: 2) + " ago";
            return card;
        }).ToList();

        var allReadings = snapshots.SelectMany(snapshot => snapshot.Readings).ToList();
        var csvPreview = _csvExporter.Export(snapshots.First().Readings.Take(5));

        return new DashboardViewModel
        {
            Hours = hours,
            MachineCount = snapshots.Count,
            TotalSensorReadings = allReadings.Count,
            FleetAverageTemperatureCelsius = Math.Round(allReadings.Average(reading => reading.TemperatureCelsius), 2),
            FleetAverageVibrationMillimetersPerSecond = Math.Round(allReadings.Average(reading => reading.VibrationMillimetersPerSecond), 2),
            FleetAverageEnergyKilowatts = Math.Round(allReadings.Average(reading => reading.EnergyKilowatts), 2),
            GeneratedAtHumanized = now.Humanize(),
            Machines = cards,
            CsvPreview = csvPreview,
            Warning = warning
        };
    }
}
