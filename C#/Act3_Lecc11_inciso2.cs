internal class Act3_Lecc11_inciso2
{
    private static void Main(string[] args)
    {
        int op = 0, suma = 0, c = 0;
        Console.Write("Ingrese una lista de numeros a sumar (numero max: 9)");

        while (op < 9)
        {
            if (int.TryParse(Console.ReadLine(), out op))
            {
                suma = op + c;
                c = suma;
            }
        }
        Console.WriteLine("La suma total del los numeros ingresados es: " + suma);
    }
}