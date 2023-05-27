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
            //                        marc_Id = marca.marc_Id,
            //                        marc_Nombre = marca.marc_Nombre,
            //                        marc_cantidad = marca.tbProductos.Where(x => x.marc_Id == marca.marc_Id).Count()
            //                    }).ToList();

            var marcas = await _OdoremContext.tbMarcas.Include(x => x.tbProductos)
                .Select(md => new MarcasDto
                {
                    marc_Id = md.marc_Id,
                    marc_Nombre = md.marc_Nombre,
                    marc_cantidad = md.tbProductos.Count(p => p.marc_Id == md.marc_Id)
                }).ToListAsync();

            var marcasMap = _mapper.Map<List<MarcasDto>>(marcas);
            return marcasMap;
        }
    }
}