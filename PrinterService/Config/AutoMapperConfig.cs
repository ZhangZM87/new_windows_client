using AutoMapper;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Dto;
using PrinterUtility.Config;
using NamedPipe.Messages;

namespace PrinterService.Config;

public class AutoMapperConfig : IInitialize
{
    public static IMapper Mapper;

    public int Order()
    {
        return 0;
    }

    public void Initialize()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile(new EntityMappingProfile());
        });
        Mapper = config.CreateMapper();
    }
}

public class EntityMappingProfile : Profile
{
    public EntityMappingProfile()
    {
        CreateMap<int, bool>().ConvertUsing(src => src == 1);
        CreateMap<bool, int>().ConvertUsing(src => src ? 1 : 0);
        CreateMap<PendingPrintTask, PrintJobs>().ReverseMap();
        CreateMap<PrinterStatusMessage, CloudPrinter>().ReverseMap();
        CreateMap<CloudPrinter, CloudPrinter>().ReverseMap();
        CreateMap<CloudPrinter, PushDeviceStatusDto>().ReverseMap();
        CreateMap<Device, CloudPrinterChangeMessage>()
            .ReverseMap();
    }
}
