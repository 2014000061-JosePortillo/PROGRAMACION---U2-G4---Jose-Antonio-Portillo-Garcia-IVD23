internal class Act2_Lecc10_inciso1
{
    private static void Main(string[] args)
    {
        Console.WriteLine("===PRIMEROS 20 MULTIPLOS DE 4===");

        for (int num = 1; num <= 80; num++)
        {
            if (num % 4 == 0)
            {
                Console.WriteLine(num);
            }
        }
    }
}