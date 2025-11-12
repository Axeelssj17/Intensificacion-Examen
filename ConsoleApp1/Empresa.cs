using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Empresa
    {
        public string NombreEmpresa { get; set; }
        public List<Empleadoadmin> EmpleadosAdmin { get; set; } = new List<Empleadoadmin>();
        public List<EmpleadoProd> EmpleadosProd { get; set; } = new List<EmpleadoProd>();
    }
}
