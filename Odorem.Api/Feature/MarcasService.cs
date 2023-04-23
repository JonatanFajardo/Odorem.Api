using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Odorem.Api.Feature.Dtos;
using Odorem.Api.Odorem;

namespace Odorem.Api.Feature
{
    public class MarcasService
    {
        private readonly DB_OdoremContext _OdoremContext;
        private readonly IMapper _mapper;
        public MarcasService(DB_OdoremContext odoremContext, IMapper mapper)
        {
            _OdoremContext = odoremContext;
            _mapper = mapper;
        }

        public async Task<List<MarcasDto>> ObtenerMarcasAsync()
        {
            var marcas = await _OdoremContext.tbMarcas.ToListAsync();
            var marcasMap = _mapper.Map<List<MarcasDto>>(marcas);
            return marcasMap;
        }
    }
}
