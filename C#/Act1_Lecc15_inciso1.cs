internal class Act1_Lecc15_inciso1
{
    private static void Main(string[] args)
    {
        int cant, cont = 0, op, suma = 0;
        Console.WriteLine("===CUENTAS: RUEDA DE LA FORTUNA===");
        Console.WriteLine("Bienvenido, elija una opcion:");
        Console.WriteLine("1 - Cuenta de ventas");
        Console.WriteLine("2 - Salir");
        if (int.TryParse(Console.ReadLine(), out op))
        {
            while (op != 2)
            {
                switch (op)
                {
                    case 1:
                        Console.Write("Cantidad de dinero en ventas obtenida: ");
                        if (int.TryParse(Console.ReadLine(), out cant))
                        {
                            suma = cant + cont;
                            cont = suma;
                            Console.WriteLine("Total de ventas: " + suma);
                            Console.WriteLine("1 - Seguir o 2 - Salir ");
                            int.TryParse(Console.ReadLine(), out op);
                            Console.Clear();
                        }
                        break;

                    case 2:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Seleccione opcion valida");
                        int.TryParse(Console.ReadLine(), out op);
                        break;
                }
            }
        }
    }
}