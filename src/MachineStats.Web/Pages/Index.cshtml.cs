using FluentValidation;
using MachineStats.Web.Models;
using MachineStats.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MachineStats.Web.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IMachineDashboardService _dashboardService;
    private readonly IValidator<DashboardQuery> _validator;

    public IndexModel(IMachineDashboardService dashboardService, IValidator<DashboardQuery> validator)
    {
        _dashboardService = dashboardService;
        _validator = validator;
    }

    public DashboardViewModel Dashboard { get; private set; } = DashboardViewModel.Empty();

    public async Task<IActionResult> OnGetAsync([FromQuery] int hours = 24, CancellationToken cancellationToken = default)
    {
        var query = new DashboardQuery { Hours = hours };
        var result = await _validator.ValidateAsync(query, cancellationToken);

        var safeHours = result.IsValid ? query.Hours : 24;
        var warning = result.IsValid ? null : string.Join(" ", result.Errors.Select(error => error.ErrorMessage));

        Dashboard = await _dashboardService.BuildAsync(safeHours, warning, cancellationToken);
        return Page();
    }
}
