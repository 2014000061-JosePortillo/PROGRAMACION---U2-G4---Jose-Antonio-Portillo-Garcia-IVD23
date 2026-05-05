internal class Act3_Lecc10_inciso1
{
    private static void Main(string[] args)
    {
        int num, suma = 0, div, i;
        Console.WriteLine("===NUMEROS PRIMOS: SUMA===");

        for (num = 1; num <= 22; num++)
        {
            div = 0;
            for (i = 1; i <= num; i++)
            {
                if (num % i == 0)
                {
                    div = div + 1;
                }
            }
            if (div == 2)
            {
                suma = suma + num;
            }
        }
        Console.WriteLine("La suma total de los números primos entre 1 y 22 es: " + suma);
    }
}