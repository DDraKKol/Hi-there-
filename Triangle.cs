using System;

namespace PR1_Triangle
{
    public class Triangle
    {
        public decimal A { get; private set; }
        public decimal B { get; private set; }
        public decimal C { get; private set; }

        // Об'єкт створюється лише для коректних сторін.
        public Triangle(decimal a, decimal b, decimal c)
        {
            if (!AreSidesPositive(a, b, c))
                throw new ArgumentException("Сторони трикутника мають бути додатними.");
            if (!CanFormTriangle(a, b, c))
                throw new ArgumentException("З таких сторін трикутник не існує.");

            A = a;
            B = b;
            C = c;
        }


        // Перевірка, що одна сторона додатна.
        public static bool IsPositive(decimal side)
        {
            return side > 0;
        }

        // Перевірка, що всі три сторони додатні.
        public static bool AreSidesPositive(decimal a, decimal b, decimal c)
        {
            return IsPositive(a) && IsPositive(b) && IsPositive(c);
        }

        // Умова існування: сума будь-яких двох сторін більша за третю.
        public static bool CanFormTriangle(decimal a, decimal b, decimal c)
        {
            return a + b > c && a + c > b && b + c > a;
        }



        public decimal GetPerimeter()
        {
            return A + B + C;
        }

        public double GetSemiPerimeter()
        {
            return (double)GetPerimeter() / 2.0;
        }

        // Формула Герона: S = sqrt(p(p-a)(p-b)(p-c)).
        public double GetArea()
        {
            double p = GetSemiPerimeter();
            return Math.Sqrt(p * (p - (double)A) * (p - (double)B) * (p - (double)C));
        }


        public bool IsEquilateral()
        {
            return A == B && B == C;
        }

    
        public bool IsIsosceles()
        {
            return A == B || B == C || A == C;
        }

        public decimal GetLongestSide()
        {
            return Math.Max(A, Math.Max(B, C));
        }

       .
        public bool IsRight()
        {
            decimal longest = GetLongestSide();
            decimal sumOfSquares = A * A + B * B + C * C - longest * longest;
            return longest * longest == sumOfSquares;
        }

       
        public string GetKind()
        {
            if (IsEquilateral())
                return "рівносторонній";
            if (IsRight())
                return IsIsosceles() ? "прямокутний рівнобедрений" : "прямокутний";
            if (IsIsosceles())
                return "рівнобедрений";
            return "довільний (різносторонній)";
        }
    }
}
