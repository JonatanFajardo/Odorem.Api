using AutoMapper;
using Odorem.Api.Models;

namespace Odorem.Api
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<tbProductos, ProductosDto>();
        }
    }
}
