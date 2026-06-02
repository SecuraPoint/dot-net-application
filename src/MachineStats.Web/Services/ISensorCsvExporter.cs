using MachineStats.Web.Models;

namespace MachineStats.Web.Services;

public interface ISensorCsvExporter
{
    string Export(IEnumerable<SensorReading> readings);
}
