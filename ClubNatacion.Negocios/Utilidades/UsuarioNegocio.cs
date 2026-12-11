using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubNatacion.Entidades.Modelos;
using ClubNatacion.Datos.Servicios;

namespace ClubNatacion.Negocios.Utilidades
{
    public class UsuarioNegocio
    {
        private readonly UsuarioDatos _datos = new UsuarioDatos();

        public Usuario Login(string username, string password)
        {
           
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            
            return _datos.ValidarLogin(username, password);
        }
    }
}
    
