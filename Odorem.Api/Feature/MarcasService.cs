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
            //var productos = await _OdoremContext.tbProductos.ToListAsync();

            //var marcas = (from marca in await _OdoremContext.tbMarcas.ToListAsync()
            //                    select new MarcasDto
            //                    {
            //                        IdMarca = marca.IdMarca,
            //                        Nombre = marca.Nombre,
            //                        marc_cantidad = marca.tbProductos.Where(x => x.IdMarca == marca.IdMarca).Count()
            //                    }).ToList();

            var marcas = await _OdoremContext.tbMarcas.Include(x => x.tbProductos)
                .Select(md => new MarcasDto
                {
                    IdMarca = md.IdMarca,
                    Nombre = md.Nombre,
                    marc_cantidad = md.tbProductos.Count(p => p.IdMarca == md.IdMarca)
                }).ToListAsync();

            var marcasMap = _mapper.Map<List<MarcasDto>>(marcas);
            return marcasMap;
        }
    }
}