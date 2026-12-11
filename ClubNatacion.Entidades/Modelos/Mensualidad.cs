using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Entidades.Modelos
{
    public class Mensualidad
    {
        public int Id { get; set; }
        public int IdAlumno { get; set; }
        public string Mes { get; set; }
        public int Anio { get; set; }
        public decimal Monto { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaPago { get; set; }
    }
}