using MachineStats.Web.Models;

namespace MachineStats.Web.Services;

public interface ISensorReadingProvider
{
    Task<IReadOnlyList<MachineReadingSnapshot>> GetLatestAsync(int hours, CancellationToken cancellationToken);
}
