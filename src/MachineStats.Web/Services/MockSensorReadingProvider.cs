using MachineStats.Web.Models;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using NodaTime;
using Polly;

namespace MachineStats.Web.Services;

public sealed class MockSensorReadingProvider : ISensorReadingProvider
{
    private const string MockMachinesJson = """
    [
      { "Id": "CNC-1001", "Name": "CNC Mill Alpha", "ProductionLine": "Line A", "Location": "Hall 1", "Manufacturer": "MoriTech", "InstalledYear": 2019 },
      { "Id": "PRESS-2040", "Name": "Hydraulic Press Beta", "ProductionLine": "Line B", "Location": "Hall 2", "Manufacturer": "PressWorks", "InstalledYear": 2017 },
      { "Id": "ROBOT-330", "Name": "Assembly Robot Gamma", "ProductionLine": "Line C", "Location": "Hall 3", "Manufacturer": "RoboFab", "InstalledYear": 2021 },
      { "Id": "OVEN-77", "Name": "Curing Oven Delta", "ProductionLine": "Line D", "Location": "Hall 4", "Manufacturer": "ThermoForge", "InstalledYear": 2016 }
    ]
    """;

    private readonly IMemoryCache _cache;
    private readonly IClock _clock;
    private readonly AsyncPolicy<IReadOnlyList<MachineReadingSnapshot>> _retryPolicy;

    public MockSensorReadingProvider(IMemoryCache cache, IClock clock)
    {
        _cache = cache;
        _clock = clock;
        _retryPolicy = Policy<IReadOnlyList<MachineReadingSnapshot>>
            .Handle<Exception>()
            .WaitAndRetryAsync(2, attempt => TimeSpan.FromMilliseconds(25 * attempt));
    }

    public Task<IReadOnlyList<MachineReadingSnapshot>> GetLatestAsync(int hours, CancellationToken cancellationToken)
    {
        var cacheKey = $"machine-sensor-readings-{hours}";

        return _cache.GetOrCreateAsync(cacheKey, async cacheEntry =>
        {
            cacheEntry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(15);
            return await _retryPolicy.ExecuteAsync(() => Task.FromResult(GenerateSnapshots(hours)));
        })!;
    }

    private IReadOnlyList<MachineReadingSnapshot> GenerateSnapshots(int hours)
    {
        var machines = JsonConvert.DeserializeObject<List<Machine>>(MockMachinesJson) ?? [];
        var now = _clock.GetCurrentInstant().ToDateTimeOffset();
        var readingsPerMachine = Math.Max(6, Math.Min(hours, 168));

        return machines.Select((machine, machineIndex) =>
        {
            var random = new Random(8_000 + machineIndex * 101 + hours);
            var readings = Enumerable.Range(0, readingsPerMachine)
                .Select(offset => BuildReading(machine.Id, machineIndex, offset, readingsPerMachine, random, now))
                .OrderBy(reading => reading.TimestampUtc)
                .ToList();

            return new MachineReadingSnapshot(machine, readings);
        }).ToList();
    }

    private static SensorReading BuildReading(
        string machineId,
        int machineIndex,
        int offset,
        int readingsPerMachine,
        Random random,
        DateTimeOffset now)
    {
        var age = readingsPerMachine - offset;
        var wave = Math.Sin(offset / 2.0 + machineIndex);
        var riskBias = machineIndex == 1 ? 1.8 : machineIndex == 3 ? 1.1 : 0.0;

        return new SensorReading(
            MachineId: machineId,
            TimestampUtc: now.AddHours(-age),
            TemperatureCelsius: Math.Round(55 + machineIndex * 4 + wave * 4 + random.NextDouble() * 2 + riskBias * 3, 2),
            VibrationMillimetersPerSecond: Math.Round(2.5 + machineIndex * 0.6 + Math.Abs(wave) * 1.4 + random.NextDouble() + riskBias, 2),
            EnergyKilowatts: Math.Round(40 + machineIndex * 8 + random.NextDouble() * 9 + Math.Abs(wave) * 4, 2),
            PressureBar: Math.Round(4.5 + machineIndex * 0.3 + random.NextDouble() * 0.8, 2));
    }
}
