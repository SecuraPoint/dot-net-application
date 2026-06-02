using FluentAssertions;
using MachineStats.Web.Models;
using MachineStats.Web.Validation;

namespace MachineStats.Web.Tests;

public sealed class DashboardQueryValidatorTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(24)]
    [InlineData(168)]
    public void DashboardQueryValidator_accepts_supported_time_windows(int hours)
    {
        var validator = new DashboardQueryValidator();

        var result = validator.Validate(new DashboardQuery { Hours = hours });

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(169)]
    public void DashboardQueryValidator_rejects_unsupported_time_windows(int hours)
    {
        var validator = new DashboardQueryValidator();

        var result = validator.Validate(new DashboardQuery { Hours = hours });

        result.IsValid.Should().BeFalse();
    }
}
