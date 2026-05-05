internal class Act3_Lecc9_inciso1
{
    private static void Main(string[] args)
    {
        int num;
        Console.WriteLine("===NUMEROS IMPARES===");
        Console.Write("Escriba un numero: ");
        num = int.Parse(Console.ReadLine());

        for (int i = num; i <= 20; i++)
        {
            if (i % 2 != 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}