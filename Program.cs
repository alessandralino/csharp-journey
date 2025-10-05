using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        while (true)
        {
            string line = Console.ReadLine();
            if (string.IsNullOrEmpty(line)) continue;

            int n = int.Parse(line);
            if (n == 0) break;

            bool?[] bits = new bool?[32]; // null = unknown, false = 0, true = 1

            for (int i = 0; i < n; i++)
            {
                string[] parts = Console.ReadLine().Split();
                string op = parts[0];
                int a = int.Parse(parts[1]);

                if (op == "SET")
                {
                    bits[a] = true;
                }
                else if (op == "CLEAR")
                {
                    bits[a] = false;
                }
                else
                {
                    int b = int.Parse(parts[2]);

                    if (op == "AND")
                    {
                        bits[a] = And(bits[a], bits[b]);
                    }
                    else if (op == "OR")
                    {
                        bits[a] = Or(bits[a], bits[b]);
                    }
                }
            }

            // Output from bit 31 (MSB) to bit 0 (LSB)
            for (int i = 31; i >= 0; i--)
            {
                if (bits[i] == null)
                    Console.Write("?");
                else if (bits[i] == true)
                    Console.Write("1");
                else
                    Console.Write("0");
            }
            Console.WriteLine();
        }
    }

    static bool? And(bool? x, bool? y)
    {
        if (x == false || y == false) return false;
        if (x == true && y == true) return true;
        return null; // unknown
    }

    static bool? Or(bool? x, bool? y)
    {
        if (x == true || y == true) return true;
        if (x == false && y == false) return false;
        return null; // unknown
    }
}