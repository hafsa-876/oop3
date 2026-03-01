using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace areafloat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float length;
            float area;
            string str;
            Console.WriteLine("Enter length:");
            str = Console.ReadLine();
            length = float.Parse(str);
            area = length * length;
            Console.WriteLine("this area is: ");
            Console.Write(area);
            Console.ReadKey();

        }
    }
}
