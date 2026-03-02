using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    internal class EnvioEstandarStrategy : ICosteEnvioStrategy
    {
        public double CalcularCoste(double precioProducto)
        {
            return 5;
        }
    }
}
