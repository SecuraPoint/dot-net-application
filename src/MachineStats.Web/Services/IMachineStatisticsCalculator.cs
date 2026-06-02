using MachineStats.Web.Models;

namespace MachineStats.Web.Services;

public interface IMachineStatisticsCalculator
{
    MachineHealthStats Calculate(MachineReadingSnapshot snapshot);
}
