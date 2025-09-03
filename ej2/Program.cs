//Desarrolle un programa que calcule el área total en manzanas de un terreno rectangular en una finca nicaragüense, donde el usuario ingresa
//la longitud y el ancho en varas (1 manzana = 1,428.8 varas²), utilizando una cantidad fija de 5 varas de ancho y la longitud como entrada.


class Program
{
    static void Main()
    {
        const double manzanas = 1428.8;
        Console.Write("Ingrese el valor de la longitud: ");
        double longitud = Convert.ToDouble(Console.ReadLine());
        double areaTotal;
        longitud *= 5;
        areaTotal = longitud / manzanas;
        Console.WriteLine($"El area total es: {areaTotal:F2} ");
    }
}


