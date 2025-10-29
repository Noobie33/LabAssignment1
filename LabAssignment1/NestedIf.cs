using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabAssignment1
{
    internal class NestedIf
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            if (number > 0)
            {
                Console.WriteLine("The number is positive.");

                if (number % 2 == 0)
                    Console.WriteLine("It is even.");
                else
                    Console.WriteLine("It is odd.");
            }
            else if (number < 0)
            {
                Console.WriteLine("The number is negative.");

                if (number % 2 == 0)
                    Console.WriteLine("It is even.");
                else
                    Console.WriteLine("It is odd.");
            }
            else
            {
                Console.WriteLine("The number is zero.");
            }
        }
    }
}
