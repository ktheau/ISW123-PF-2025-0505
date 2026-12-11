using ClubNatacion.Datos.Servicios;
using ClubNatacion.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Negocios.Utilidades
{
    public class MensualidadNegocio
    {
        private readonly MensualidadDatos _datos = new MensualidadDatos();
        private readonly EmailServicio _email = new EmailServicio();

        public DataTable ObtenerMensualidades()
        {
            return _datos.ListarMensualidades();
        }

        public bool RegistrarPago(Mensualidad mensualidad, string nombreAlumno, string correoAlumno)
        {
            if (mensualidad.IdAlumno <= 0)
                throw new Exception("Debe seleccionar un alumno.");

            if (mensualidad.Monto <= 0)
                throw new Exception("El monto debe ser mayor a cero.");

            bool correoEnviado = _email.NotificarPagoMensualidad(nombreAlumno, mensualidad.Monto, mensualidad.Mes, correoAlumno);

            if (!correoEnviado)
                throw new Exception("Fallo el envio del recibo por correo.");

            mensualidad.Estado = "pagado";
            mensualidad.FechaPago = DateTime.Now;

            return _datos.InsertarMensualidad(mensualidad);
        }
    }
}
