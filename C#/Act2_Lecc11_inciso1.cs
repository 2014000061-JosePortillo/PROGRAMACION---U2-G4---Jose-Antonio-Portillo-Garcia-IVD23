internal class Act2_Lecc11_inciso1
{
    private static void Main(string[] args)
    {
        int num, i;
        double result;
        Console.WriteLine("==FACTORIALES DE UN NUMERO===");
        Console.WriteLine("Ingrese un número:");
        result = 1;

        if (int.TryParse(Console.ReadLine(), out num))
        {
            for (i = 1; i <= num; i++)
            {
                result = result * i;
            }
            Console.WriteLine("El factorial de " + num + " es: " + result);
        }
    }
}