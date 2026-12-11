using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Entidades.Modelos
{
    public class Resultado
    {
        public int Id { get; set; }
        public int IdCompetencia { get; set; }
        public int IdAlumno { get; set; }
        public string Estilo { get; set; }
        public TimeSpan Tiempo { get; set; }
        public int Posicion { get; set; }
    }
}