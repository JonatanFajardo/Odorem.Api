namespace Odorem.Api.Feature.Dtos
{
    public class ProductoDetalleDto
    {
        public int IdProducto { get; set; }
        public string LinkDocumento { get; set; }
        public string NombreDocumento { get; set; }
        public string Nombre { get; set; }
        public string Description { get; set; }
        public decimal? PrecioBruto { get; set; }
        public decimal? PrecioNeto { get; set; }
        public int? IdMarca { get; set; }
        public string Sexo { get; set; }
        public int? AnioLanzamiento { get; set; }
        public int? IdGenero { get; set; }
        public int? IdTipoFragancia { get; set; }
        public int? IdCategoria { get; set; }
        public string NotasPrincipales { get; set; }
        public string marca { get; set; }
        public decimal? Precio { get; set; }
        public string nombreGenero { get; set; }
        public string categoria { get; set; }
        public string tipoFragancia { get; set; }
    }
}
