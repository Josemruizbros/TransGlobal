using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransGlobal
{
    internal class Pedido
    {
        //variables de instancia
        private double PrecioProducto;
        private ICosteEnvioStrategy estrategia;

        //constructores
        public Pedido(double precio)
        {
            this.PrecioProducto = precio;
            this.estrategia = new EnvioEstandarStrategy();
        }

        //setters
        public void SetEstrategia(ICosteEnvioStrategy estrategia)
        {
            this.estrategia = estrategia;
        }

        //métodos
        public void MostrarTotal()
        {
            Console.WriteLine(this.PrecioProducto + " " + this.estrategia.CalcularCoste(this.PrecioProducto));
        }
    }
}
