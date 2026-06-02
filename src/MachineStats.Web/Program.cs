using FluentValidation;
using MachineStats.Web.Mapping;
using MachineStats.Web.Models;
using MachineStats.Web.Services;
using MachineStats.Web.Validation;
using NodaTime;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    builder.Services.AddRazorPages();
    builder.Services.AddMemoryCache();
    builder.Services.AddAutoMapper(typeof(MachineMappingProfile));
    builder.Services.AddSingleton<IClock>(SystemClock.Instance);
    builder.Services.AddSingleton<IValidator<DashboardQuery>, DashboardQueryValidator>();
    builder.Services.AddSingleton<ISensorReadingProvider, MockSensorReadingProvider>();
    builder.Services.AddSingleton<IMachineStatisticsCalculator, MachineStatisticsCalculator>();
    builder.Services.AddSingleton<ISensorCsvExporter, SensorCsvExporter>();
    builder.Services.AddSingleton<IMachineDashboardService, MachineDashboardService>();

    var app = builder.Build();

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
    }

    app.UseStaticFiles();
    app.UseRouting();
    app.MapRazorPages();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The MachineStats demo application terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program
{
}
