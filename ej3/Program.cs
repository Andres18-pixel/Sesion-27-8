using System;

//Desarrolle un programa que calcule el tiempo total en horas de un viaje en bus desde Managua a Granada, donde el usuario ingresa la velocidad
//promedio en kilómetros por hora como entrada, asumiendo una distancia fija de 40 kilómetros.

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la velocidad promedio en km/h: ");
        double velocidad = Convert.ToDouble(Console.ReadLine());
        double distanciaFija = 40;
        double tiempo = distanciaFija / velocidad;



        Console.WriteLine($"El tiempo total en horas de un viaje en bus desde Managua a Granada teniendo en cuenta que la velocidad promedio es de: {velocidad} serian aproximadamente: {tiempo:F2}");
    }
}