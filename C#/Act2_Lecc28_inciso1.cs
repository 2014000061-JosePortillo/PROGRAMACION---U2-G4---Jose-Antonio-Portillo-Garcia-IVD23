internal class Act2_Lecc28_inciso1
{
    private static void Main(string[] args)
    {
        int cant, cont = 0, op, suma = 0, cantf;

        do
        {
            Console.WriteLine("===CUENTAS: RUEDA DE LA FORTUNA===");
            Console.WriteLine("Bienvenido, elija una opcion :");
            Console.WriteLine("1 - Niño");
            Console.WriteLine("2 - Adulto");
            Console.WriteLine("3 - Salir");

            if (!int.TryParse(Console.ReadLine(), out op)) continue;

            switch (op)
            {
                case 1:
                    Console.Write("Cantidad de boletos vendidos: ");
                    cant = int.Parse(Console.ReadLine());
                    cantf = 10 * cant;
                    suma = cant + cont;
                    cont = suma;
                    Console.Clear();
                    Console.WriteLine("Cantidad de boletos de niño vendidos: " + suma);
                    Console.WriteLine("Total de ventas: " + cantf);
                    Console.WriteLine("1 - Seguir o 3 - Salir ");
                    op = int.Parse(Console.ReadLine());
                    Console.Clear();
                    break;

                case 2:
                    Console.Write("Cantidad de boletos vendidos: ");
                    cant = int.Parse(Console.ReadLine());
                    cantf = 15 * cant;
                    suma = cant + cont;
                    cont = suma;
                    Console.Clear();
                    Console.WriteLine("Cantidad de boletos de adulto vendidos: " + suma);
                    Console.WriteLine("Total de ventas: " + cantf);
                    Console.WriteLine("1 - Seguir o 3 - Salir ");
                    op = int.Parse(Console.ReadLine());
                    Console.Clear();
                    break;

                case 3:
                    Console.WriteLine("SALIENTO DEL SISTEMA...");
                    break;

                default:
                    Console.WriteLine("Seleccione una opcion valida");
                    break;
            }
        } while (op != 3);
    }
}