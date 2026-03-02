using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    internal interface ICosteEnvioStrategy
    {
        //métodos
        public abstract double CalcularCoste(double precioProducto);
    }
}
