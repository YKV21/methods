using System;
using System.Collections.Generic;
using System.Text;

namespace methods
{
    internal static class Printer
    {
        public static void Print(string name)
        {
            Console.WriteLine(name);
        }
        public static void Print(string name1 = "chenibud", int chislo = 10)
        {
            Console.WriteLine(name1 + " " + chislo.ToString());
        }
    }
}
