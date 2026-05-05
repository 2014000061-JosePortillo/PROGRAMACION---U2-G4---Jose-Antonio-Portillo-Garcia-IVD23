internal class Act3_Lecc15_inciso1
{
    private static void Main(string[] args)
    {
        int num, suma, mult, cant;
        Console.WriteLine("===NUMEROS PRIMOS ENTRE EL 1 AL 100===");
        suma = 0;
        cant = 0;

        for (num = 1; num <= 20; num++)
        {
            mult = num * 7;
            Console.WriteLine("Múltiplo " + num + ": " + mult);
            suma = suma + mult;

            if (mult % 2 == 0)
            {
                cant = cant + 1;
            }
        }
        Console.WriteLine("Hay " + cant + " numeros pares en total");
        Console.WriteLine("La suma total de los multiplos de 7 es: " + suma);
    }
}