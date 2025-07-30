using AutoMapper;
using Odorem.Api.Feature.Dtos;
using Odorem.Api.Models;

namespace Odorem.Api
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<tbProductos, ProductosDto>().ReverseMap();
            CreateMap<tbMedidas, MedidasDto>().ReverseMap();
            CreateMap<tbMarcas, MarcasDto>().ReverseMap();
            CreateMap<tbFAQ, FAQDto>().ReverseMap();
            CreateMap<tbNoticiasFragancias, NoticiasFraganciasDto>().ReverseMap();
        }
    }
}