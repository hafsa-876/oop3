using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            int sum = 0;
            Console.Write("enter number:");
            num = int.Parse(Console.ReadLine());
            while (num != -1) 
            {
                sum = sum + num;
                Console.Write("enter number: ");
                num = int.Parse(Console.ReadLine());
        }
            Console.WriteLine("the total sum is {0}", sum);
            Console.Read();
        }
}
