internal class Act2_Lecc9_inciso1
{
    private static void Main(string[] args)
    {
        int num;
        num = 0;
        Console.WriteLine("===ACCESO A NIVEL 5===");
        while (num < 350) {
            Console.WriteLine("Cantidad de monedas del jugador:");
            num = int.Parse(Console.ReadLine());
            Console.WriteLine("Tienes "+num+" monedas");
            if (num >= 350)
            {
                Console.WriteLine("NIVEL DESBLOQUEADO!!!");
            }
            else {
                Console.WriteLine("NO TIENES ACCESO, FALTAN MONEDAS!!!");
            }
        }
    }
}