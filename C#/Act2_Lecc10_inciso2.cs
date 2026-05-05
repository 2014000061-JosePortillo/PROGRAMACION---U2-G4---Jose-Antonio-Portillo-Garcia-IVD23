internal class Act2_Lecc10_inciso2
{
    private static void Main(string[] args)
    {
        int num, dato;
        Console.WriteLine("===NUMEROS PARES===");
        Console.Write("Escriba un numero: ");

        if (int.TryParse(Console.ReadLine(), out dato))
        {
            for (num = 2; num <= dato; num += 2)
            {
                Console.WriteLine(num);
            }
        }
    }
}