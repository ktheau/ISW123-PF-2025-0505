using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Entidades.Modelos
{

    [AttributeUsage(AttributeTargets.Class)]
    public class EntidadNatacionAttribute : Attribute
    {
        public string NombreModulo { get; }
        public string Descripcion { get; }

        public EntidadNatacionAttribute(string nombreModulo, string descripcion)
        {
            NombreModulo = nombreModulo;
            Descripcion = descripcion;
        }
    }
}
