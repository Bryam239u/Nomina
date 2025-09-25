using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nomina.Clases
{
    internal class DatosJson
    {
        public Datos pagos { get; set; }
        public DateTime UltimaActualizacion { get; set; }
        public DatosJson()
        {
            pagos = new Datos();
            UltimaActualizacion = DateTime.Now;
        }
    }
}
