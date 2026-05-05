internal class Program
{
    private static void Main(string[] args)
    {
        int num, cant, m;
        Console.WriteLine("===BASCULA===");
        m = 0;
        while (m < 1000)
        {
            Console.WriteLine("Cantidad de manzanas que desea adquirir:");
            cant = int.Parse(Console.ReadLine());
            num = 180;
            m = num * cant;
            Console.WriteLine("Tienes "+m+" gramos en manzanas");
            if (m >= 1000)
            {
                Console.WriteLine("Ha llegado al kilo de manzanas");
            }
            else {
                Console.WriteLine("Falta para llegar al kilo de manzanas");
            }
        }
    }
}