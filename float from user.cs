using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace float_as_input
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String str;
            Console.WriteLine("Enter floating point: ");
            str = Console.ReadLine();
            float num = float.Parse(str);
            Console.WriteLine("The Floating Value is: ");
            Console.Write(num);
            Console.ReadKey();
        }
    }
}
