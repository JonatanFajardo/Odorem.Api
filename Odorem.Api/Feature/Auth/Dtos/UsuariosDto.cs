namespace Odorem.Api.Feature.Auth.Dtos
{
    public class UsuariosDto
    {
        public int UsuarioId { get; set; }
        public string Codigo { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int RolId { get; set; }
        public int UsuarioIngresa { get; set; }
        public DateTime FechaIngresa { get; set; }
        public int? UsuarioModifica { get; set; }
        public DateTime? FechaModifica { get; set; }

        public string Token { get; set; }
    }
}
