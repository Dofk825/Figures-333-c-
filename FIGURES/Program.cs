using System;

namespace FiguresProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите радиус круга: ");
            double r = double.Parse(Console.ReadLine());

            double circumference = 2 * Math.PI * r;
            Console.WriteLine($"Длина окружности: {circumference:F2}");

            double area = Math.PI * Math.Pow(r, 2);
            Console.WriteLine($"Площадь круга: {area:F2}");

            double volume = (4.0 / 3.0) * Math.PI * Math.Pow(r, 3);
            Console.WriteLine($"Объем шара: {volume:F2}");

        }
    }
}
