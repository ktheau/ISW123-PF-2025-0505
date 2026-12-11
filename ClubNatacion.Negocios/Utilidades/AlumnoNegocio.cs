using ClubNatacion.Datos.Servicios;
using ClubNatacion.Entidades.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Negocios.Utilidades
{
    public class AlumnoNegocio
    {
        private readonly AlumnoDatos _datos = new AlumnoDatos();
        private readonly EmailServicio _email = new EmailServicio();

        public DataTable ObtenerAlumnos()
        {
            return _datos.ListarAlumnos();
        }

        public bool GuardarAlumno(Alumno alumno)
        {
            if (string.IsNullOrWhiteSpace(alumno.Nombre) || string.IsNullOrWhiteSpace(alumno.Apellido))
                throw new Exception("El nombre y el apellido son obligatorios.");

            if (alumno.Edad < 3)
                throw new Exception("La edad minima para inscribirse es de 3 años.");

            if (!alumno.PagoInscripcion)
                throw new Exception("No se puede inscribir al alumno sin confirmar el pago de inscripcion.");

            bool correoEnviado = _email.NotificarInscripcion(alumno.Nombre + " " + alumno.Apellido, alumno.Correo);

            if (!correoEnviado)
                throw new Exception("Fallo el envio del correo. Verifique la conexion.");

            return _datos.InsertarAlumno(alumno);
        }

        public bool EliminarAlumno(string nombreCompleto)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                throw new Exception("Debe ingresar el nombre completo del alumno.");

            bool correoEnviado = _email.NotificarEliminacion(nombreCompleto);

            if (!correoEnviado)
                throw new Exception("Fallo el envio del correo de eliminacion.");

            return _datos.EliminarAlumnoPorNombre(nombreCompleto);
        }
    }
}