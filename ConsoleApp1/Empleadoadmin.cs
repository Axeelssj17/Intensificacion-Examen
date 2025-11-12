using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Empleadoadmin
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }

        public string Sueldo { get; set; }

        public string SueldoHorasExtras { get; set; }
        public string HorasExtrasTrabajadas { get; set; } 
        public string TotalCobrar { get; set; }
    }
}
