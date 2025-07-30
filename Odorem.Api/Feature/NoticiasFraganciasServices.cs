using AutoMapper;
using Odorem.Api.Feature.Dtos;
using Odorem.Api.Odorem;

namespace Odorem.Api.Feature
{
    public class NoticiasFraganciasServices
    {
        private readonly DB_OdoremContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        public NoticiasFraganciasServices(DB_OdoremContext context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            _configuration = configuration;
        }

        public List<NoticiasFraganciasDto> ObtenerNoticiasFragancias()
        {
            string dominioImagen = _configuration.GetValue<string>("dominioImagen") + "noticias/";
            var NoticiasFragancias = (from noticias in _context.tbNoticiasFragancias.AsQueryable().ToList()
                                      select new NoticiasFraganciasDto
                                      {
                                          IdNoticiasFragancias = noticias.IdNoticiasFragancias,
                                          Titulo = noticias.Titulo,
                                          Contenido = noticias.Contenido,
                                          FechaPublicacion = noticias.FechaPublicacion,
                                          Autor = noticias.Autor,
                                          Fuente = noticias.Fuente,
                                          ImagenUrl = dominioImagen + noticias.ImagenUrl,
                                          Enlace = noticias.Enlace,
                                          Etiquetas = noticias.Etiquetas,
                                      }).OrderBy(x => x.FechaPublicacion);
            var NoticiasFraganciasMapeo = _mapper.Map<List<NoticiasFraganciasDto>>(NoticiasFragancias);
            return NoticiasFraganciasMapeo;
        }

        public List<NoticiasFraganciasDto> ObtenerNoticiasFraganciasHome()
        {
            int cantidad = 2;
            var NoticiasFragancias = _context.tbNoticiasFragancias.AsQueryable().Take(cantidad).ToList();
            var NoticiasFraganciasMapeo = _mapper.Map<List<NoticiasFraganciasDto>>(NoticiasFragancias);
            return NoticiasFraganciasMapeo;
        }
    }
}
