namespace MachineStats.Web.Models;

public sealed class Machine
{
    public Machine()
    {
    }

    public Machine(string id, string name, string productionLine, string location, string manufacturer, int installedYear)
    {
        Id = id;
        Name = name;
        ProductionLine = productionLine;
        Location = location;
        Manufacturer = manufacturer;
        InstalledYear = installedYear;
    }

    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProductionLine { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public int InstalledYear { get; set; }
}
