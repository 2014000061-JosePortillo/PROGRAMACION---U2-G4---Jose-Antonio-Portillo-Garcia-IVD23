internal class Act2_Lecc15_inciso2
{
    private static void Main(string[] args)
    {
        int billete, contador100, suma100, i;
        Console.WriteLine("===CLASIFICACION DE BILLETES===");
        contador100 = 0;
        suma100 = 0;
        for (i = 1; i <= 10; i++)
        {
            Console.Write("Ingrese la denominación del billete " + i + ": ");
            if (int.TryParse(Console.ReadLine(), out billete))
            {
                if (billete == 100)
                {
                    contador100 = contador100 + 1;
                    suma100 = suma100 + 100;
                }
            }
        }
        Console.WriteLine("Cantidad de billetes de $100 encontrados: " + contador100);
        Console.WriteLine("Dinero total en billetes de $100: $" + suma100);
    }
}