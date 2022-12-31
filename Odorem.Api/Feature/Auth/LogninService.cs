using Odorem.Api.Models;
using Odorem.Api.Odorem;
namespace Odorem.Api.Feature.Auth
{
    public class LogninService
    {
        private DB_OdoremContext _OdoremContext;

        public LogninService(DB_OdoremContext odoremContext)
        {
            _OdoremContext = odoremContext;
        }

        public Usuarios AuthenticateAccess(string user, string pass)
        {
            var usuario = _OdoremContext.Usuarios.Where(x => x.Usuario == user && x.Contrasena == pass).FirstOrDefault();
            //if (usuario is null)
            return usuario;




            //throw new NotImplementedException();
        }
    }
}
