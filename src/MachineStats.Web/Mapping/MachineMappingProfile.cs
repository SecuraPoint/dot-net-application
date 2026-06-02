using AutoMapper;
using Humanizer;
using MachineStats.Web.Models;

namespace MachineStats.Web.Mapping;

public sealed class MachineMappingProfile : Profile
{
    public MachineMappingProfile()
    {
        CreateMap<MachineHealthStats, MachineCardViewModel>()
            .ForMember(destination => destination.Id, option => option.MapFrom(source => source.Machine.Id))
            .ForMember(destination => destination.Name, option => option.MapFrom(source => source.Machine.Name))
            .ForMember(destination => destination.ProductionLine, option => option.MapFrom(source => source.Machine.ProductionLine))
            .ForMember(destination => destination.Location, option => option.MapFrom(source => source.Machine.Location))
            .ForMember(destination => destination.Manufacturer, option => option.MapFrom(source => source.Machine.Manufacturer))
            .ForMember(destination => destination.InstalledYear, option => option.MapFrom(source => source.Machine.InstalledYear))
            .ForMember(destination => destination.Status, option => option.MapFrom(source => source.Status.ToString().Humanize()))
            .ForMember(destination => destination.LastSeenHumanized, option => option.Ignore());
    }
}
