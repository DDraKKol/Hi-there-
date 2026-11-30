using System;
using System.Globalization;

namespace PR1_Triangle
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Характеристики трикутника за трьома сторонами");

            decimal a, b, c;
            if (!TryReadSide("a", out a) || !TryReadSide("b", out b) || !TryReadSide("c", out c))
            {
                Console.WriteLine("Помилка: введено не число.");
                return;
            }

            if (!Triangle.AreSidesPositive(a, b, c))
            {
                Console.WriteLine("Помилка: одна зі сторін не є додатною.");
                return;
            }

            if (!Triangle.CanFormTriangle(a, b, c))
            {
                Console.WriteLine("Трикутник з такими сторонами не існує.");
                return;
            }

            Triangle triangle = new Triangle(a, b, c);
            PrintResults(triangle);
        }

        static bool TryReadSide(string name, out decimal value)
        {
            Console.Write("Введіть сторону " + name + ": ");
            string text = Console.ReadLine();
            if (text == null)
            {
                value = 0;
                return false;
            }
            text = text.Trim().Replace(',', '.');
            return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        static void PrintResults(Triangle t)
        {
            Console.WriteLine("Трикутник існує.");
            Console.WriteLine("Периметр: " + t.GetPerimeter().ToString(CultureInfo.CurrentCulture));
            Console.WriteLine("Площа (формула Герона): " + t.GetArea().ToString("F4", CultureInfo.CurrentCulture));
            Console.WriteLine("Вид трикутника: " + t.GetKind());
        }
    }
}
