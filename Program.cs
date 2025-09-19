using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static List<string> historial = new List<string>();

    static void Main(string[] args)
    {
        bool continuar = true;

        do
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("      MENÚ DE OPERACIONES BÁSICAS    ");
            Console.WriteLine("=====================================");
            Console.WriteLine("1. División y Residuo");
            Console.WriteLine("2. Calcular Área de una Figura");
            Console.WriteLine("3. Calcular Raíz de un Número");
            Console.WriteLine("4. Serie Fibonacci");
            Console.WriteLine("5. Calculadora de Divisas");
            Console.WriteLine("6. Salir");
            Console.WriteLine("=====================================");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();
            if (opcion == null) opcion = "";
            historial.Add($"Opción seleccionada: {opcion}");

            switch (opcion)
            {
                case "1":
                    CalcularDivisionYResiduo();
                    break;
                case "2":
                    CalcularArea();
                    break;
                case "3":
                    CalcularRaiz();
                    break;
                case "4":
                    SerieFibonacci();
                    break;
                case "5":
                    CalculadoraDivisas();
                    break;
                case "6":
                    ExportarListaATxt(historial, "historial.txt");
                    continuar = false;
                    Console.WriteLine("Gracias por usar el programa. ¡Adiós!");
                    break;
                default:
                    historial.Add($"Opción inválida: {opcion}");
                    Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                    break;
            }

            if (continuar)
            {
                Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey();
            }

        } while (continuar);
    }

    static void CalcularDivisionYResiduo()
    {
        Console.WriteLine("\n--- División y Residuo ---");
        Console.Write("Ingrese el primer valor (dividendo): ");
        int valor1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Ingrese el segundo valor (divisor): ");
        int valor2 = Convert.ToInt32(Console.ReadLine());

        if (valor2 == 0)
        {
            Console.WriteLine("Error: No se puede dividir por cero.");
            return;
        }

        int division = valor1 / valor2;
        int residuo = valor1 % valor2;

        Console.WriteLine($"El resultado de la división es: {division}");
        Console.WriteLine($"El residuo de la división es: {residuo}");
        historial.Add($"División y Residuo: Dividendo={valor1}, Divisor={valor2}, Resultado={division}, Residuo={residuo}");
    }

    static void CalcularArea()
    {
        Console.WriteLine("\n--- Calcular Área de una Figura ---");
        Console.WriteLine("a. Cuadrado");
        Console.WriteLine("b. Rectángulo");
        Console.WriteLine("c. Círculo");
        Console.WriteLine("d. Rombo");
        Console.Write("Seleccione la figura: ");
        string figuraInput = Console.ReadLine() ?? "";
        string figura = figuraInput.ToLower();

        switch (figura)
        {
            case "a":
                Console.Write("Ingrese el valor del lado: ");
                double lado = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"El área del cuadrado es: {lado * lado}");
                historial.Add($"Área Cuadrado: Lado={lado}, Área={lado * lado}");
                break;
            case "b":
                Console.Write("Ingrese el valor de la base: ");
                double baseRect = Convert.ToDouble(Console.ReadLine());
                Console.Write("Ingrese el valor de la altura: ");
                double alturaRect = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"El área del rectángulo es: {baseRect * alturaRect}");
                historial.Add($"Área Rectángulo: Base={baseRect}, Altura={alturaRect}, Área={baseRect * alturaRect}");
                break;
            case "c":
                Console.Write("Ingrese el valor del radio: ");
                double radio = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"El área del círculo es: {Math.PI * Math.Pow(radio, 2)}");
                historial.Add($"Área Círculo: Radio={radio}, Área={Math.PI * Math.Pow(radio, 2)}");
                break;
            case "d":
                Console.Write("Ingrese el valor de la diagonal mayor: ");
                double dMayor = Convert.ToDouble(Console.ReadLine());
                Console.Write("Ingrese el valor de la diagonal menor: ");
                double dMenor = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"El área del rombo es: {(dMayor * dMenor) / 2}");
                historial.Add($"Área Rombo: Diagonal Mayor={dMayor}, Diagonal Menor={dMenor}, Área={(dMayor * dMenor) / 2}");
                break;
            default:
                Console.WriteLine("Opción de figura no válida.");
                historial.Add($"Opción de figura inválida: {figura}");
                break;
        }
    }

    static void CalcularRaiz()
    {
        Console.WriteLine("\n--- Calcular Raíz ---");
        Console.Write("Ingrese el número (radicando): ");
        double numero = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la raíz que desea obtener (ej. 2 para raíz cuadrada): ");
        double raiz = Convert.ToDouble(Console.ReadLine());

        if (numero < 0 && raiz % 2 == 0)
        {
            Console.WriteLine("Error: No se puede calcular la raíz par de un número negativo.");
            return;
        }

        double resultado = Math.Pow(numero, 1.0 / raiz);
        Console.WriteLine($"La raíz {raiz} de {numero} es: {resultado}");
        historial.Add($"Raíz: Número={numero}, Raíz={raiz}, Resultado={resultado}");
    }

    static void SerieFibonacci()
    {
        Console.WriteLine("\n--- Serie Fibonacci ---");
        Console.Write("Ingrese el número de términos de la serie que desea ver: ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Por favor, ingrese un número positivo.");
            return;
        }

        int a = 0, b = 1;
        string serie = "";
        Console.Write("Serie: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write(a + " ");
            serie += a + " ";
            int temp = a;
            a = b;
            b = temp + b;
        }
        Console.WriteLine();
        historial.Add($"Serie Fibonacci: Términos={n}, Serie={serie.Trim()}");
    }

    static void CalculadoraDivisas()
    {
        Console.WriteLine("\n--- Calculadora de Divisas ---");
        var tasas = new System.Collections.Generic.Dictionary<string, double>
        {
            {"USD", 17.05},
            {"EUR", 18.53},
            {"MXN", 1.0},
            {"JPY", 0.11}
        };

        Console.WriteLine("Monedas disponibles: USD, EUR, MXN, JPY");
        Console.Write("Ingrese la moneda de origen: ");
        string origen = (Console.ReadLine() ?? "").ToUpper();

        Console.Write("Ingrese la moneda de destino: ");
        string destino = (Console.ReadLine() ?? "").ToUpper();

        if (!tasas.ContainsKey(origen) || !tasas.ContainsKey(destino))
        {
            Console.WriteLine("Error: Una o ambas monedas no son válidas.");
            return;
        }

        Console.Write($"Ingrese la cantidad en {origen}: ");
        double cantidad = Convert.ToDouble(Console.ReadLine());

        double cantidadEnMXN = cantidad * tasas[origen];
        double resultado = cantidadEnMXN / tasas[destino];

        Console.WriteLine($"{cantidad} {origen} equivale a {resultado:F2} {destino}");
        historial.Add($"Conversión: {cantidad} {origen} a {destino} = {resultado:F2}");
    }

    static void ExportarListaATxt(List<string> lista, string nombreArchivo)
    {
        try
        {
            File.WriteAllLines(nombreArchivo, lista);
            Console.WriteLine($"La lista ha sido guardada exitosamente en {nombreArchivo}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocurrió un error al guardar el archivo: {ex.Message}");
        }
    }
}
