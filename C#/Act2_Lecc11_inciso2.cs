internal class Act2_Lecc11_inciso2
{
    private static void Main(string[] args)
    {
        Console.WriteLine("==NUMEROS IMPARES===");

        for (int num = 1; num <= 100; num++)
        {
            if (num % 2 != 0)
            {
                Console.WriteLine(num);
            }
        }
    }
}