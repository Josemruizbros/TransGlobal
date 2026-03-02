using TransGlobal;

class Program
{
    public static void Main(String[] args)
    {
        //crear pedido
        Pedido p = new Pedido(50);

        //asignar estrategias y mostrar el total
        p.SetEstrategia(new EnvioEstandarStrategy());
        p.MostrarTotal();
        p.SetEstrategia(new EnvioInternacionalStrategy());
        p.MostrarTotal();
        p.SetEstrategia(new RecogidaTiendaStrategy());
        p.MostrarTotal();
    }
}