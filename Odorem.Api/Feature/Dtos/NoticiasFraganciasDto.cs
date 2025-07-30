namespace Odorem.Api.Feature.Dtos
{
    public class NoticiasFraganciasDto
    {
        public int IdNoticiasFragancias { get; set; }
        public string Titulo { get; set; }
        public string Contenido { get; set; }
        public DateTime? FechaPublicacion { get; set; }
        public string Autor { get; set; }
        public string Fuente { get; set; }
        public string ImagenUrl { get; set; }
        public string Enlace { get; set; }
        public string Etiquetas { get; set; }
    }
}
