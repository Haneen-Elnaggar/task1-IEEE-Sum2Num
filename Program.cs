using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1_IEEE_
{
    internal class Program
    {
        static int Sum(int num1 , int num2)
        {
            return num1 + num2;
        }
        static void Main(string[] args)
        {
            int num1 , num2;
            Console.WriteLine("Enter first number: ");
            num1 = Convert.ToInt32 (Console.ReadLine());
            Console.WriteLine("Enter second number: ");
            num2 = Convert.ToInt32 (Console.ReadLine());

            int add = Sum(num1, num2);
            Console.WriteLine($"Sum = {add}");
        }
    }
}
