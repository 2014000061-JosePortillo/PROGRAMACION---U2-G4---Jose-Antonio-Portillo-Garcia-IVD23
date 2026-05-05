internal class Act1_Lecc11_inciso1
{
    private static void Main(string[] args)
    {
        int num;
        do
        {
            Console.WriteLine("===ESPACIOS DEL ESTACIONAMIENTO===");
            Console.Write("Numero de Espacios ocupados: ");

            if (int.TryParse(Console.ReadLine(), out num))
            {
                if (num < 200)
                {
                    Console.WriteLine("Quedan " + (200 - num) + " espacios libres");
                    Console.ReadKey();
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("Ya no hay espacios libres");
                }
            }
        } while (num != 200);
    }
}