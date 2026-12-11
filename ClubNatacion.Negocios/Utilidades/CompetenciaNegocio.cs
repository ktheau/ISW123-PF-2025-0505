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
    public class CompetenciaNegocio
    {
        private readonly CompetenciaDatos _datos = new CompetenciaDatos();
        private readonly EmailServicio _email = new EmailServicio();

        public DataTable ObtenerCompetencias() => _datos.ListarCompetencias();
        public DataTable ObtenerResultados() => _datos.ListarResultados();

        public bool RegistrarParticipacion(Competencia competencia, Resultado resultado, string nombreAlumno, string correoAlumno)
        {
            if (string.IsNullOrWhiteSpace(competencia.Nombre))
                throw new Exception("El nombre de la competencia es obligatorio.");

            bool correoEnviado = _email.NotificarCompetencia(nombreAlumno, competencia.Nombre, competencia.Fecha.ToShortDateString(), correoAlumno);

            if (!correoEnviado)
                throw new Exception("No se pudo enviar el correo de aceptacion.");

            int idNuevaCompetencia = _datos.InsertarCompetencia(competencia);

            if (idNuevaCompetencia > 0)
            {
                resultado.IdCompetencia = idNuevaCompetencia;
                return _datos.InsertarResultado(resultado);
            }

            return false;
        }
        public bool EnviarFelicitacionPodio(
            string nombreAlumno,
            string correoAlumno,
            string puestoPodio,
            string nombreCompetencia,
            string estilo,
            TimeSpan tiempo)
        {
            if (string.IsNullOrWhiteSpace(correoAlumno))
                return false;

            try
            {
                return _email.NotificarCompetencia(
                    nombreAlumno,
                    $"{nombreCompetencia} - {puestoPodio} (Estilo: {estilo}, Tiempo: {tiempo})",
                    DateTime.Now.ToShortDateString(),
                    correoAlumno
                );
            }
            catch
            {
                return false;
            }
        }
    }
}
