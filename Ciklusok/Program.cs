using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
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
            Console.WriteLine("|-------------------------------------------------->");
            /*

            List<int> szamok = new List<int>();

            Console.WriteLine("Adj meg egy számot");
            int bead = int.Parse(Console.ReadLine());

            while (bead != 0)
            {
                szamok.Add(bead);

                Console.WriteLine("Adj meg egy számot");
                bead = int.Parse(Console.ReadLine());

                Console.WriteLine("A megadott számok:");

            }
            foreach (int szam in szamok)
            {
                for ()
                {
                    
                }
            }

            Console.WriteLine("|-------------------------------------------------->");
            */

            List<int> paros = new List<int>();
            List<int> paratlan = new List<int>();
            int parosSzamlalo = 0;
            int paratlanSzamlalo = 0;
            int szamlalo = 0;
        
            while (szamlalo != 10)
            {
                Console.WriteLine("Adj meg egy számot: ");
                int szam = int.Parse(Console.ReadLine());
                if (szam % 2 == 0)
                {
                    paros.Add(szam);
                    parosSzamlalo++;
                }
                else
                {
                    paratlan.Add(szam);
                    paratlanSzamlalo++;
                }
                szamlalo++;
            }
            Console.WriteLine($"{parosSzamlalo} db páros szám, és itt a lista: {string.Join(", ", paros)}");
            Console.WriteLine($"{paratlanSzamlalo} db páratlan szám, és itt a lista: {string.Join(", ", paratlan)}");
            

            Console.WriteLine("|-------------------------------------------------->");


            string szavak = "";
            int darab = 0;
            bool befejez = false;
            while (befejez != true)
                {
                Console.WriteLine("Adj meg egy szót: ");
                szavak = Console.ReadLine();
                if (szavak.Length > 5)
                    {
                        darab = darab + 1;
                    }
                else if (szavak == "vége")
                {
                    Console.WriteLine(darab);
                    befejez = true;
                    break;
                }
            
            }

            Console.WriteLine("|-------------------------------------------------->");

            List<int> szamok = new List<int>();

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Add meg a(z) {i + 1}. számot ");
                szamok.Add(int.Parse(Console.ReadLine()));
            }

            Console.WriteLine("\nEredmények");
            foreach (int ertek in szamok)
            {
                string jel;
                if (ertek > 0)
                    jel = "pozitív";
                else if (ertek < 0)
                    jel = "negatív";
                else
                    jel = "nulla";

                string parosE;
                if (ertek % 2 == 0)
                    parosE = "páros";
                else
                    parosE = "páratlan";

                string oszthato3E;
                if (ertek % 3 == 0)
                    oszthato3E = "osztható 3-mal";
                else
                    oszthato3E = "nem osztható 3-mal";

                Console.WriteLine(ertek + " " + jel + ", " + parosE + ", " + oszthato3E);
            }


            Console.WriteLine("|-------------------------------------------------->");

            List<int> szamokLista = new List<int>();

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Add meg a(z) {i + 1}. számot ");
                szamokLista.Add(int.Parse(Console.ReadLine()));
            }

            Console.WriteLine("\nEredmények");
            foreach (int ertek in szamokLista)
            {
                string jel;
                if (ertek > 0)
                    jel = "pozitív";
                else if (ertek < 0)
                    jel = "negatív";
                else
                    jel = "nulla";

                string parosE;
                if (ertek % 2 == 0)
                    parosE = "páros";
                else
                    parosE = "páratlan";

                string oszthato3E;
                if (ertek % 3 == 0)
                    oszthato3E = "osztható 3-mal";
                else
                    oszthato3E = "nem osztható 3-mal";

                Console.WriteLine(ertek + " " + jel + ", " + parosE + ", " + oszthato3E);
            }

            Console.WriteLine("|-------------------------------------------------->");


            Console.WriteLine("Adj meg egy jelszót: ");
            string elso = Console.ReadLine();
            Console.WriteLine("Adj meg a jelszót megint");
            string masodik = Console.ReadLine();
            while (elso != masodik)
            {
                if (elso == masodik)
                {
                    Console.WriteLine("Beléphet");
                }
                else
                {
                    Console.WriteLine("Adj meg egy jelszót: ");
                    elso = Console.ReadLine();
                    Console.WriteLine("Adj meg a jelszót megint");
                    masodik = Console.ReadLine(); ;
                }
            }
            

        }
    }

}


