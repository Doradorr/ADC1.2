using System;

namespace Lab1_2
{
    public class Rhombus
    {
        public Point A { get; set; }
        public Point B { get; set; }
        public Point C { get; set; }
        public Point D { get; set; }

        public Rhombus(Point a, Point b, Point c, Point d)
        {
            A = a;
            B = b;
            C = c;
            D = d;
        }

        private double Distance(Point p1, Point p2)
        {
            return Math.Sqrt(
                Math.Pow(p2.X - p1.X, 2) +
                Math.Pow(p2.Y - p1.Y, 2));
        }

        public double CalculatePerimeter()
        {
            double side = Distance(A, B);
            return 4 * side;
        }

        public double CalculateArea()
        {
            double diagonal1 = Distance(A, C);
            double diagonal2 = Distance(B, D);

            return (diagonal1 * diagonal2) / 2;
        }

        public void Print()
        {
            Console.WriteLine("\n=== РОМБ ===");
            Console.WriteLine($"A({A.X}; {A.Y})");
            Console.WriteLine($"B({B.X}; {B.Y})");
            Console.WriteLine($"C({C.X}; {C.Y})");
            Console.WriteLine($"D({D.X}; {D.Y})");

            Console.WriteLine($"Площа: {CalculateArea():F2}");
            Console.WriteLine($"Периметр: {CalculatePerimeter():F2}");
        }
    }
}