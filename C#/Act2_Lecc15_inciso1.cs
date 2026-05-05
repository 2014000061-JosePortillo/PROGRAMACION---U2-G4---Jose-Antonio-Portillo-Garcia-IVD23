internal class Act2_Lecc15_inciso1
{
    private static void Main(string[] args)
    {
        int num, suma, div, i, cant;
        Console.WriteLine("===NUMEROS PRIMOS ENTRE EL 1 AL 100===");
        suma = 0;
        cant = 0;

        for (num = 1; num <= 100; num++)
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
                cant = cant + 1;
            }
        }
        Console.WriteLine("Hay " + cant + " numeros primos en total");
        Console.WriteLine("La suma total de los números primos entre los numeros es: " + suma);
    }
}