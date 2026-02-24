using AutoMapper;
using PrinterSmart.Models;
using PrinterSmart.Models.Vo;
using PrinterUtility.Config;

namespace PrinterSmart.Config;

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
        CreateMap<PrinterFileVo, PrinterFile>().ReverseMap();
    }
}