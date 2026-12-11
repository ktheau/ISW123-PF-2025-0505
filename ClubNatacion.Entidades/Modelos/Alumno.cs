using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Entidades.Utilidades
{
    public class Alumno
    {

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }
        public string Categoria { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public bool PagoInscripcion { get; set; }
        public string Correo { get; set; }
    }
}

