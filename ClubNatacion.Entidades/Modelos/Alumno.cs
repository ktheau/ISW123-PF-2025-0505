using ClubNatacion.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ClubNatacion.Entidades.Utilidades
{

    [EntidadNatacion("Alumnos", "Registro de nadadores inscritos en el club")]
    public class Alumno : Persona, IReportable, IComparable<Alumno>
    {

        public int Id { get; set; }
        public int Edad { get; set; }
        public CategoriaNatacion Categoria { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public bool PagoInscripcion { get; set; }

        public override string ObtenerTipo() => "Alumno Regular";

        public string ObtenerReporte() => $"{Nombre} {Apellido} - Categoria: {Categoria}";

        public int CompareTo(Alumno other)
        {
            if (other == null) return 1;
            return this.Edad.CompareTo(other.Edad);
        }
    }
}
