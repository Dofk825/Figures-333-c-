using System;

namespace FiguresProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите фигуру:");
            Console.WriteLine("1 - Круг");
            Console.WriteLine("2 - Прямоугольник");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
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

            else if (choice == 2)
            {

                Console.Write("Введите длину прямоугольника: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("Введите ширину прямоугольника: ");
                double b = double.Parse(Console.ReadLine());

                double perimeter = 2 * (a + b);
                Console.WriteLine($"Периметр прямоугольника: {perimeter:F2}");

                double arear = a * b;
                Console.WriteLine($"Площадь прямоугольника: {arear:F2}");
            }
            else
            {
                Console.WriteLine("Неверный выбор");
            }
        }
    }
}
