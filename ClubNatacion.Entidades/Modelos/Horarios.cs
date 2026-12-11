using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Entidades.Modelos
{
    public class Horario
    {
        public int Id { get; set; }
        public int IdAlumno { get; set; }
        public string DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public string Categoria { get; set; }
    }
}