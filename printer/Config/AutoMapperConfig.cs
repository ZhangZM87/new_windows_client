using AutoMapper;
using NamedPipe.Messages;
using Printer.Models.Vo;
using PrinterCommon.Models.DbModel;
using PrinterUtility.Config;

namespace Printer.Config;

public class AutoMapperConfig : IInitialize
{
    public static IMapper? Mapper;

    public int Order()
    {
        return 0;
    }

    public void Initialize()
    {
        var config = new MapperConfiguration(cfg => { cfg.AddProfile(new EntityMappingProfile()); });
        Mapper = config.CreateMapper();
    }
}

public class EntityMappingProfile : Profile
{
    public EntityMappingProfile()
    {
        CreateMap<PendingPrintTaskVo, PendingPrintTask>().ReverseMap();
        CreateMap<DeviceVo, Device>().ReverseMap();
        CreateMap<CloudPrinterAddMessage, DeviceVo>().ReverseMap();
        CreateMap<PrintJobs, PendingPrintTaskVo>().ReverseMap();
        CreateMap<PrinterStatusMessage, PrinterStatusMessage>();
    }
}