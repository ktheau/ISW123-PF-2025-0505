using ClubNatacion.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Negocios.Utilidades
{
    public class HorarioNegocio
    {
        private readonly HorarioDatos _datos = new HorarioDatos();

        public DataTable ObtenerHorarios()
        {
            return _datos.ListarHorarios();
        }

        public bool GuardarHorario(Horario horario)
        {
            if (horario.IdAlumno <= 0)
                throw new Exception("Debe seleccionar un alumno.");

            if (string.IsNullOrWhiteSpace(horario.DiaSemana))
                throw new Exception("Debe seleccionar un día de la semana.");

            if (horario.HoraInicio >= horario.HoraFin)
                throw new Exception("La hora de inicio debe ser menor a la hora de fin.");

            return _datos.InsertarHorario(horario);
        }
    }
}