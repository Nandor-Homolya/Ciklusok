using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ciklusok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adj meg egy számot: ");
            int szam1 =  int.Parse(Console.ReadLine());
            Console.WriteLine("Adj meg egy számot: ");
            int szam2 = int.Parse(Console.ReadLine());
            if (szam1 > szam2)
            {
                Console.WriteLine($"{szam1} nagyobb és {(szam1 - szam2) - 1} szám van közte");
            }
            else
            {
                Console.WriteLine($"{szam2} nagyobb és {(szam2 - szam1) - 1 } szám van közte");
            }
        }
    }
}
