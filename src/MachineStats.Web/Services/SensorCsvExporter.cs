using System.Globalization;
using CsvHelper;
using MachineStats.Web.Models;

namespace MachineStats.Web.Services;

public sealed class SensorCsvExporter : ISensorCsvExporter
{
    public string Export(IEnumerable<SensorReading> readings)
    {
        using var writer = new StringWriter(CultureInfo.InvariantCulture);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        csv.WriteRecords(readings);
        return writer.ToString();
    }
}
