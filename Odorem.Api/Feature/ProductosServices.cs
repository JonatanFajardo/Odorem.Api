using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Odorem.Api.Feature.Dtos;
using Odorem.Api.Helpers.FileFtp;
using Odorem.Api.Models;
using Odorem.Api.Odorem;

namespace Odorem.Api.Feature
{
    public class ProductosServices
    {
        private readonly DB_OdoremContext _context;
        private readonly IMapper _mapper;
        private readonly IFileFtp _fileFtp;

        public ProductosServices(DB_OdoremContext context, IFileFtp fileFtp)
        {
            _context = context;
            //_mapper = mapper;
            _fileFtp = fileFtp;
        }

        public async Task<List<ProductosDto>> ObtenerProductos()
        {
            const string dominio = "assets/images/products/";
            List<ProductosDto>? result = (from Productos in await _context.tbProductos.ToListAsync()
                                              //join Medidas in _context.tbMedidas.ToList()
                                              //on Productos.IdProducto equals Medidas.medi_Id
                                          join Marcas in await _context.tbMarcas.ToListAsync()
                                          on Productos.IdMarca equals Marcas.IdMarca
                                          select new ProductosDto
                                          {
                                              IdProducto = Productos.IdProducto,
                                              Nombre = Productos.Nombre,
                                              Description = Productos.Description,
                                              Precio = Productos.PrecioBruto,
                                              LinkDocumento = dominio + Productos.NombreDocumento,
                                              //Documento = await _fileFtp.DownloadAsync(Productos.LinkDocumento),
                                              IdMarca = Marcas.IdMarca,
                                              marca = Marcas.Nombre,
                                          }).ToList();
            Random random = new Random();
            List<ProductosDto> productosAleatorios = result.OrderBy(x => random.Next()).ToList();
            return productosAleatorios;
        }

        public async Task<ProductoDetalleDto> BuscarProducto(int id)
        {
            const string dominio = "https://odorems.000webhostapp.com/assets/images/products/";
            ProductoDetalleDto? result = (from Productos in await _context.tbProductos.ToListAsync()
                                          join Marcas in await _context.tbMarcas.ToListAsync()
                                          on Productos.IdMarca equals Marcas.IdMarca
                                          join Genero in await _context.tbGeneros.ToListAsync()
                                          on Productos.IdGenero equals Genero.IdGenero
                                          join Categoria in await _context.tbCategorias.ToListAsync()
                                          on Productos.IdCategoria equals Categoria.IdCategoria
                                          join tbTipoFragancias in await _context.tbTipoFragancias.ToListAsync()
                                          on Productos.IdTipoFragancia equals tbTipoFragancias.IdTipoFragancia
                                          where Productos.IdProducto == id
                                          select new ProductoDetalleDto
                                          {
                                              IdProducto = Productos.IdProducto,
                                              Nombre = Productos.Nombre,
                                              Description = Productos.Description,
                                              Precio = Productos.PrecioBruto,
                                              LinkDocumento = dominio + Productos.NombreDocumento,
                                              AnioLanzamiento = Productos.AnioLanzamiento,
                                              nombreGenero = Genero.Nombre,
                                              IdGenero = Genero.IdGenero,
                                              categoria = Categoria.Nombre,
                                              IdCategoria = Categoria.IdCategoria,
                                              tipoFragancia = tbTipoFragancias.Nombre,
                                              IdTipoFragancia = tbTipoFragancias.IdTipoFragancia,
                                              NotasPrincipales = Productos.NotasPrincipales,
                                              IdMarca = Marcas.IdMarca,
                                              marca = Marcas.Nombre,
                                          }).FirstOrDefault();
            return result;
        }

        public async Task<List<ProductosDto>> ObtenerProductosSimilaresPorFragancia(int IdFragancia, int Cantidad)
        {
            const string dominio = "https://odorems.000webhostapp.com/assets/images/products/";
            List<ProductosDto>? result = (from Productos in await _context.tbProductos.ToListAsync()
                                          join Marcas in await _context.tbMarcas.ToListAsync()
                                          on Productos.IdMarca equals Marcas.IdMarca
                                          join Genero in await _context.tbGeneros.ToListAsync()
                                          on Productos.IdGenero equals Genero.IdGenero
                                          join Categoria in await _context.tbCategorias.ToListAsync()
                                          on Productos.IdCategoria equals Categoria.IdCategoria
                                          join tbTipoFragancias in await _context.tbTipoFragancias.ToListAsync()
                                          on Productos.IdTipoFragancia equals tbTipoFragancias.IdTipoFragancia
                                          where tbTipoFragancias.IdTipoFragancia == IdFragancia
                                          select new ProductosDto
                                          {
                                              IdProducto = Productos.IdProducto,
                                              Nombre = Productos.Nombre,
                                              Description = Productos.Description,
                                              Precio = Productos.PrecioBruto,
                                              LinkDocumento = dominio + Productos.NombreDocumento,
                                              categoria = Categoria.Nombre,
                                              IdCategoria = Categoria.IdCategoria,
                                          }).ToList();


            // Obtener 4 productos aleatorios
            Random random = new Random();
            List<ProductosDto> productosAleatorios = result.OrderBy(x => random.Next()).Take(Cantidad).ToList();
            return productosAleatorios;
        }

        public async Task<List<ProductosDto>> ObtenerProductosSimilares(int Cantidad)
        {
            const string dominio = "https://odorems.000webhostapp.com/assets/images/products/";
            List<ProductosDto>? result = (from Productos in await _context.tbProductos.ToListAsync()
                                          join Marcas in await _context.tbMarcas.ToListAsync()
                                          on Productos.IdMarca equals Marcas.IdMarca
                                          join Genero in await _context.tbGeneros.ToListAsync()
                                          on Productos.IdGenero equals Genero.IdGenero
                                          join Categoria in await _context.tbCategorias.ToListAsync()
                                          on Productos.IdCategoria equals Categoria.IdCategoria
                                          join tbTipoFragancias in await _context.tbTipoFragancias.ToListAsync()
                                          on Productos.IdTipoFragancia equals tbTipoFragancias.IdTipoFragancia
                                          select new ProductosDto
                                          {
                                              IdProducto = Productos.IdProducto,
                                              Nombre = Productos.Nombre,
                                              Description = Productos.Description,
                                              Precio = Productos.PrecioBruto,
                                              LinkDocumento = dominio + Productos.NombreDocumento,
                                              categoria = Categoria.Nombre,
                                              IdCategoria = Categoria.IdCategoria,
                                          }).ToList();


            // Obtener 4 productos aleatorios
            Random random = new Random();
            List<ProductosDto> productosAleatorios = result.OrderBy(x => random.Next()).Take(Cantidad).ToList();
            return productosAleatorios;
        }

        public async Task<List<ProductosDto>> ObtenerProductosNovedades(int Cantidad = 4)
        {
            const string dominio = "https://odorems.000webhostapp.com/assets/images/products/";
            List<ProductosDto>? result = (from Productos in await _context.tbProductos.ToListAsync()
                                              //join Medidas in _context.tbMedidas.ToList()
                                              //on Productos.IdProducto equals Medidas.medi_Id
                                          join Marcas in await _context.tbMarcas.ToListAsync()
                                          on Productos.IdMarca equals Marcas.IdMarca
                                          where Productos.AnioLanzamiento != 0
                                          select new ProductosDto
                                          {
                                              IdProducto = Productos.IdProducto,
                                              Nombre = Productos.Nombre,
                                              Description = Productos.Description,
                                              Precio = Productos.PrecioBruto,
                                              LinkDocumento = dominio + Productos.NombreDocumento,
                                              AnioLanzamiento = Productos.AnioLanzamiento,
                                              //Documento = await _fileFtp.DownloadAsync(Productos.LinkDocumento),
                                              IdMarca = Marcas.IdMarca,
                                              marca = Marcas.Nombre,
                                          }).ToList();
            Random random = new Random();
            List<ProductosDto> productosAleatorios = result.OrderByDescending(x => x.AnioLanzamiento).Take(Cantidad).OrderBy(x => random.Next()).ToList();
            return productosAleatorios;
        }


        public List<MedidasDto> ObtenerMedidas()
        {
            var medidas = _context.tbMedidas.AsQueryable().ToList();
            var medidasMapeo = _mapper.Map<List<MedidasDto>>(medidas);
            return medidasMapeo;
        }
    }
}