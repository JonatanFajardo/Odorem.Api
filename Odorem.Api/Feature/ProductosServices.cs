using AutoMapper;
using Odorem.Api.Feature.Dtos;
using Odorem.Api.Odorem;

namespace Odorem.Api.Feature
{
    public class ProductosServices
    {
        private DB_OdoremContext _context;
        private IMapper _mapper;
        public ProductosServices(DB_OdoremContext context)
        {
            _context = context;
        }

        public List<ProductosDto> ObtenerProductos()
        {
            List<ProductosDto>? result = (from Productos in _context.tbProductos.ToList()
                                          join Medidas in _context.tbMedidas.ToList()
                                          on Productos.prod_Id equals Medidas.medi_Id
                                          join Marcas in _context.tbMarcas.ToList()
                                          on Productos.prod_Id equals Marcas.marc_Id
                                          select new ProductosDto
                                          {
                                              prod_Id = Productos.prod_Id,
                                              prod_Nombre = Productos.prod_Nombre,
                                              prod_Precio = Productos.prod_Precio,
                                              medida = Medidas.medi_Medida,
                                              marca = Marcas.marc_Nombre,
                                          }).ToList();
            return result;
        }

        public List<MedidasDto> ObtenerMedidas()
        {
            var medidas = _context.tbMedidas.AsQueryable().ToList();
            var medidasMapeo = _mapper.Map<List<MedidasDto>>(medidas);
            return medidasMapeo;
        }


    }
}
