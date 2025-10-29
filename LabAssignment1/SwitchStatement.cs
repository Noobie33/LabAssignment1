using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabAssignment1
{
    internal class SwitchStatement
    {
        static void Main(string[] args)
        {
            Console.WriteLine( "Enter day number: ");
            int dayNo;
            dayNo = int.Parse(Console.ReadLine());

            switch(dayNo)
            {
                case 1:
                Console.WriteLine( "Sunday");
                break;
                case 2:
                Console.WriteLine( "Monday");
                break;

                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Saturday");
                    break;
                default:
                    Console.WriteLine("Invalid number! Please enter a number between 1 and 7.");
                    break;
               
            }
        }

    }
}
