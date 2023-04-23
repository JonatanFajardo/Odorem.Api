using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using Odorem.Api.Feature.Dtos;
using Odorem.Api.Helpers.FileFtp;
using Odorem.Api.Odorem;

namespace Odorem.Api.Feature
{
    public class ProductosServices
    {
        private DB_OdoremContext _context;
        private IMapper _mapper;
        private IFileFtp _fileFtp;
        public ProductosServices(DB_OdoremContext context, IFileFtp fileFtp)
        {
            _context = context;
            //_mapper = mapper;
            _fileFtp = fileFtp;
        }

        public List<ProductosDto> ObtenerProductos()
        {
            List<ProductosDto>? result = (from Productos in _context.tbProductos.ToList()
                                          //join Medidas in _context.tbMedidas.ToList()
                                          //on Productos.prod_Id equals Medidas.medi_Id
                                          join Marcas in _context.tbMarcas.ToList()
                                          on Productos.marc_Id equals Marcas.marc_Id
                                          select new ProductosDto
                                          {
                                              prod_Id = Productos.prod_Id,
                                              prod_Nombre = Productos.prod_Nombre,
                                              prod_Precio = Productos.prod_PrecioBruto,
                                              prod_LinkDocumento = Productos.prod_LinkDocumento,
                                              //prod_Documento = await _fileFtp.DownloadAsync(Productos.prod_LinkDocumento),
                                              marc_Id = Marcas.marc_Id,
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
