using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static int add(int n1, int n2)
        { 
        return n1 + n2 ;
        }
        static void Main(string[] args)
        {
            int num1;
            int num2;
            Console.WriteLine("Enter number");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter  second number");
            num2 = int.Parse(Console.ReadLine());
            int Result = add(num1, num2);
            Console.WriteLine("sum is{0}", Result);

        }
    }
}
