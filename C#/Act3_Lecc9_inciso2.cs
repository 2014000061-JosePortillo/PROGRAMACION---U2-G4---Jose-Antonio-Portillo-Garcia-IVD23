internal class Act3_Lecc9_inciso2
{
    private static void Main(string[] args)
    {
        int num, i, c;
        Console.WriteLine("===NUMEROS PRIMOS===");
        Console.Write("Escriba un numero a evaluar: ");
        num = int.Parse(Console.ReadLine());
        i = 1;
        c = 0;
        while (i <= num)
        {
            if (num % i == 0)
            {
                c = c + 1;
            }
            i = i + 1;
        }
        if (c == 2)
        {
            Console.WriteLine("El numero es primo");
        }
        else
        {
            Console.WriteLine("El numero no es primo");
        }
    }
}