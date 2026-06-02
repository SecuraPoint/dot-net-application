using MachineStats.Web.Models;

namespace MachineStats.Web.Services;

public interface IMachineDashboardService
{
    Task<DashboardViewModel> BuildAsync(int hours, string? warning, CancellationToken cancellationToken);
}
