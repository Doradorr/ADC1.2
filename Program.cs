using System;
using System.Text;

namespace Lab1_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            HashTable hashTable =
                new HashTable(10);

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("=== ЛР 1.2 ===");
                Console.WriteLine("1. Додати ромб");
                Console.WriteLine("2. Показати хеш-таблицю");
                Console.WriteLine("0. Вихід");

                Console.Write("\nВибір: ");
                string choice =
                    Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Rhombus rhombus =
                            CreateRhombus();

                        hashTable.Add(rhombus);

                        Pause();
                        break;

                    case "2":
                        hashTable.PrintTable();
                        Pause();
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine(
                            "Невірний вибір!");
                        Pause();
                        break;
                }
            }
        }

        static Rhombus CreateRhombus()
        {
            Console.WriteLine(
                "\nВведіть координати вершин:");

            Point A = ReadPoint("A");
            Point B = ReadPoint("B");
            Point C = ReadPoint("C");
            Point D = ReadPoint("D");

            return new Rhombus(A, B, C, D);
        }

        static Point ReadPoint(string name)
        {
            Console.Write($"X{name}: ");
            double x =
                Convert.ToDouble(Console.ReadLine());

            Console.Write($"Y{name}: ");
            double y =
                Convert.ToDouble(Console.ReadLine());

            return new Point(x, y);
        }

        static void Pause()
        {
            Console.WriteLine(
                "\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
