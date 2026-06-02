using FluentValidation;
using MachineStats.Web.Models;

namespace MachineStats.Web.Validation;

public sealed class DashboardQueryValidator : AbstractValidator<DashboardQuery>
{
    public DashboardQueryValidator()
    {
        RuleFor(query => query.Hours)
            .InclusiveBetween(1, 168)
            .WithMessage("The dashboard supports a time window from 1 to 168 hours.");
    }
}
