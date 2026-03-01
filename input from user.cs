using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace getting_input_from_user
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String str;
            str = Console.ReadLine();
            Console.WriteLine("you have inputted: ");
            Console.WriteLine(str);
            Console.ReadKey();
        }
    }
}
