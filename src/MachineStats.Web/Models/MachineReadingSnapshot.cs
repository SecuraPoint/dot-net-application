namespace MachineStats.Web.Models;

public sealed record MachineReadingSnapshot(Machine Machine, IReadOnlyList<SensorReading> Readings);
