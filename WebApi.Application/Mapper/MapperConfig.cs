namespace WebApiApi.Application.Mapper;

public class MapperConfig : Profile
{
    public MapperConfig()
    {
        CreateMap<User, UserDto>();
        CreateMap<Address, AddressDto>();
        CreateMap<Geo, GeoDto>();
        CreateMap<Company, CompanyDto>();
    }
}