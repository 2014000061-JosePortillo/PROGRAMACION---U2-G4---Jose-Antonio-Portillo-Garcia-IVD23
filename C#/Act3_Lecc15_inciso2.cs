internal class Act3_Lecc15_inciso2
{
    private static void Main(string[] args)
    {
        int num, suma, div, i, cant;
        Console.WriteLine("===NUMEROS PRIMOS ENTRE 300 al 1===");
        suma = 0;
        cant = 0;

        for (num = 300; num >= 1; num--)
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
                cant = cant + 1;
            }
            if (num % 2 == 0)
            {
                suma = suma + num;
            }
        }
        Console.WriteLine("Hay " + cant + " numeros primos en total");
        Console.WriteLine("La suma total de los numeros pares es: " + suma);
    }
}