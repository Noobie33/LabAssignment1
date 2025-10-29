using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabAssignment1
{
    internal class IfStatement
    {
        static void Main(string[] args)
        {
            Console.WriteLine( "Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            if (age < 18)
            {
                Console.WriteLine("You are a Minor");
            }
            else if (age > 18 && 60 > age)
            {
                Console.WriteLine("You are an Adult");
            }
            else 
            {
                Console.WriteLine("You are a Senior");
            }

            Console.ReadKey();
        }
    }
}
