internal class Act3_Lecc11_inciso1
{
    private static void Main(string[] args)
    {
        int num, num2, suma = 0, div, i;
        Console.WriteLine("===NUMEROS PRIMOS: SUMA===");
        Console.WriteLine("Escriba 2 numeros: ");
        num = int.Parse(Console.ReadLine());
        num2 = int.Parse(Console.ReadLine());

        for (int j = num; j <= num2; j++)
        {
            div = 0;
            for (i = 1; i <= j; i++)
            {
                if (j % i == 0)
                {
                    div = div + 1;
                }
            }

            if (div == 2)
            {
                suma = suma + j;
            }
        }
        Console.WriteLine("La suma total de los números primos entre los numeros es: " + suma);
    }
}