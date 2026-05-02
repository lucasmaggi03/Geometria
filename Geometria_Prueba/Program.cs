using Geometria;

class Program
{
    static void Main()
    {
        // --- CÁLCULO DEL CÍRCULO ---
        Console.WriteLine("=== CÁLCULO DEL CÍRCULO ===");
        Circulo miCirculo = new Circulo();

        Console.Write("Ingrese el radio del círculo: ");
        // Leemos el teclado y convertimos a double
        double r = double.Parse(Console.ReadLine());
        miCirculo.Radio = r;

        Console.WriteLine($"El perímetro es: {miCirculo.CalcularPerimetro()}");
        Console.WriteLine($"La superficie es: {miCirculo.CalcularSuperficie()}");
        Console.WriteLine();

        // --- CÁLCULO DEL TRIÁNGULO ---
        Console.WriteLine("=== CÁLCULO DEL TRIÁNGULO ===");
        Triangulo miTriangulo = new Triangulo();

        Console.Write("Ingrese Lado 1: ");
        miTriangulo.LadoUno = double.Parse(Console.ReadLine());

        Console.Write("Ingrese Lado 2: ");
        miTriangulo.LadoDos = double.Parse(Console.ReadLine());

        Console.Write("Ingrese Lado 3: ");
        miTriangulo.LadoTres = double.Parse(Console.ReadLine());

        Console.WriteLine($"El perímetro del triángulo es: {miTriangulo.CalcularPerimetro()}");

        // Pausa para ver los resultados
        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}