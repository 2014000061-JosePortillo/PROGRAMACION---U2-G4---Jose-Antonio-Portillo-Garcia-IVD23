internal class Act2_Lecc11_inciso3
{
    private static void Main(string[] args)
    {
        int num, num2;
        Console.WriteLine("===NUMEROS PRIMOS===");
        Console.Write("Escriba 2 numeros para ver cuales son multiplos de 4: ");
        num = int.Parse(Console.ReadLine());
        num2 = int.Parse(Console.ReadLine());

        if (num < num2)
        {
            for (int i = num; i <= num2; i++)
            {
                if (i % 4 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        if (num2 < num)
        {
            for (int i = num2; i <= num; i++)
            {
                if (i % 4 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}