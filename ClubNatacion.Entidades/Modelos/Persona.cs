using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Entidades.Modelos
{
    public interface IReportable
    {
        string ObtenerReporte();
    }

    public abstract class Persona
    {
        private string _nombre;

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacio.");
                _nombre = value;
            }
        }

        public string Apellido { get; set; }

        public abstract string ObtenerTipo();
    }
}
