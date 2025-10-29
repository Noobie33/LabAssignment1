using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabAssignment1
{
    internal class ForLoop
    {
        static void Main(string[] args)
        {
             Console.WriteLine("Even numbers between 1 and 50:");

        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write(i+" ");
            }
        }
            Console.ReadKey();
        }
    }
}
