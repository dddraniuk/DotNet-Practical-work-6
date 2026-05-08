using System;

namespace OopBasics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Point2D p1 = new Point2D();
            Point2D p2 = new Point2D(3, 4);
            Point2D p3 = new Point2D(-2, 5);
            Point2D p4 = new Point2D(p2);
            Point2D p5 = new Point2D(10, -3);

            Console.WriteLine("Створені точки:");
            Console.WriteLine(p1);
            Console.WriteLine(p2);
            Console.WriteLine(p3);
            Console.WriteLine(p4);
            Console.WriteLine(p5);

            Console.WriteLine("\nВідстань між p2 та p3:");
            Console.WriteLine($"{p2.DistanceTo(p3):F2}");

            Console.WriteLine("\nВідстань між p1 та p5:");
            Console.WriteLine($"{Point2D.Distance(p1, p5):F2}");

            Point2D middle = p2.Midpoint(p3);
            Console.WriteLine("\nСередина між p2 та p3:");
            Console.WriteLine(middle);

            Console.WriteLine("\nКількість створених точок:");
            Console.WriteLine(Point2D.Count);

            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("Тестування класу Temperature:");

            Temperature t1 = new Temperature();
            Temperature t2 = new Temperature(-10);
            Temperature t3 = new Temperature(120);
            Temperature t4 = Temperature.FromFahrenheit(100);
            Temperature t5 = new Temperature(-500);

            Console.WriteLine($"За замовчуванням: {t1}");
            Console.WriteLine($"Холодно:          {t2}");
            Console.WriteLine($"Гаряче:           {t3}");
            Console.WriteLine($"З Фаренгейта:    {t4}");
            Console.WriteLine($"Абсолютний нуль:  {t5}");

            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("Тестування Garbage Collector:");

            TestGC();

            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine($"Кількість точок після очищення пам'яті: {Point2D.Count}");
        }

        static void TestGC()
        {
            Point2D temp1 = new Point2D(1, 1);
            Point2D temp2 = new Point2D(2, 2);
            Console.WriteLine($"Кількість точок всередині методу: {Point2D.Count}");
        }
    }
}