internal class Act4_Lecc23_inciso1
{
    private static void Main(string[] args)
    {
        int op;
        Console.WriteLine("===TABLAS DE MULTIPLICAR===");
        Console.Write("Digite el numero de la tabla: ");

        if (int.TryParse(Console.ReadLine(), out op))
        {
            Console.WriteLine("Tabla de multiplicar del No. " + op);

            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine(op + " x " + i + " = " + (i * op));
            }
        }
    }
}