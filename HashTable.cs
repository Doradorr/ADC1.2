using System;
using System.Collections.Generic;

namespace Lab1_2
{
    public class HashTable
    {
        private List<Rhombus>[] table;
        private int size;

        public HashTable(int size)
        {
            this.size = size;
            table = new List<Rhombus>[size];

            for (int i = 0; i < size; i++)
            {
                table[i] = new List<Rhombus>();
            }
        }

        // Метод ділення
        private int GetHash(double perimeter)
        {
            return (int)perimeter % size;
        }

        public void Add(Rhombus rhombus)
        {
            int index = GetHash(
                rhombus.CalculatePerimeter());

            table[index].Add(rhombus);

            Console.WriteLine(
                $"Ромб додано у комірку [{index}]");
        }

        public void PrintTable()
        {
            Console.WriteLine("\n=== ХЕШ-ТАБЛИЦЯ ===");

            for (int i = 0; i < size; i++)
            {
                Console.Write($"[{i}] -> ");

                if (table[i].Count == 0)
                {
                    Console.WriteLine("порожньо");
                    continue;
                }

                foreach (var rhombus in table[i])
                {
                    Console.Write(
                        $"Периметр = {rhombus.CalculatePerimeter():F2} | ");
                }

                Console.WriteLine();
            }
        }
    }
}
