using AutoMapper;
using MiApi.Models;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Contacto, ContactoDto>();

        CreateMap<ContactoDto, Contacto>();
    }
}