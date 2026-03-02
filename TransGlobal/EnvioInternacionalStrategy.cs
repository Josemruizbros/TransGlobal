using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    internal class EnvioInternacionalStrategy : ICosteEnvioStrategy
    {
        public double CalcularCoste(double precioProducto)
        {
            return precioProducto * 0.15;
        }
    }
}
