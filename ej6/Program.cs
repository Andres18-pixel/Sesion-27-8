
using System;

// Desarrolle un programa que calcule la cantidad total de baldes de leche producida en un día en una lechería de Estelí,
// utilizando como entradas el volumen promedio por vaca en litros y el número total de vacas ordeñadas, ambos proporcionados por el usuario
// (1 balde = 20 litros).

class Program
{
    static void Main()
    {
        const double baldes = 20;

        Console.Write("Ingrese el volumen promedio por vaca en litros: ");
        double volumen = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese el numero total de vacas ordeñadas: ");
        double vacas = Convert.ToDouble(Console.ReadLine());

        double totalLitros = volumen * vacas;
        double totalBaldes = Math.Floor(totalLitros / baldes);

        Console.Write($"La cantidad total de baldes de leche producida en un dia de lecheria de Esteli son: {totalBaldes} ");
    }
} 
    