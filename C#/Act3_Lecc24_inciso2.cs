internal class Act3_Lecc24_inciso2
{
    private static void Main(string[] args)
    {
        int num, suma, div, i, cant;
        Console.WriteLine("===SUMA DE NUMEROS ENTEROS===");

        if (int.TryParse(Console.ReadLine(), out num))
        {
            suma = 0;
            cant = 0;
            
            for (int j = num; j >= 1; j--)
            {
                div = 0;
                for (i = 1; i <= j; i++)
                {
                    div = div + 1;
                }
                suma = suma + j;
                Console.WriteLine(j);
            }
            Console.WriteLine("La suma total de los numeros es: " + suma);
        }
    }
}