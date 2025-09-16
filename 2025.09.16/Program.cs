using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2025._09._16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //-- 1.feladat --//
            Console.WriteLine("-- 1.feladat --");
            Console.WriteLine("Hello world!");

            //-- 2.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 2.feladat --");

            Console.WriteLine("Írd be a neved:");
            var name = Console.ReadLine();
            Console.WriteLine("Szia {0}!", name);

            //-- 3.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 3.feladat --");

            Console.WriteLine("Írj be egy számot:");
            int szam = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");

            Console.WriteLine("A számod 2x: {0}", szam * 2);

            //-- 4.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 4.feladat --");

            Console.WriteLine("Írjon be 2db számot");
            int szam1 = Convert.ToInt32(Console.ReadLine());
            int szam2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");

            Console.WriteLine("Az összegük: {0}", szam1 + szam2);
            Console.WriteLine("A különbségük: {0}", szam1 - szam2);
            Console.WriteLine("A szorzatuk: {0}", szam1 * szam2);
            Console.WriteLine("A hányadosa: {0}", szam1 / szam2);

            //-- 5.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 5.feladat --");

            Console.WriteLine("Írjon be 2db számot");
            int szam3 = Convert.ToInt32(Console.ReadLine());
            int szam4 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");

            if (szam3 > szam4)
            {
                Console.WriteLine("A nagyobbik szám: {0}", szam3);
            }

            else if (szam3 < szam4)
            {
                Console.WriteLine("A nagyobik szám: {0}", szam4);
            }
            else if (szam3 == szam4) 
            {
                Console.WriteLine("A két szám ugyanakkora");
            }

            //-- 6.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 6.feladat --");

            Console.WriteLine("Írjon be 3db számot:");
            int szam5 = Convert.ToInt32(Console.ReadLine());
            int szam6 = Convert.ToInt32(Console.ReadLine());
            int szam7 = Convert.ToInt32(Console.ReadLine());
            int legkisebb = szam5;
            if (szam7 < legkisebb) 
            { 
                legkisebb = szam7;
            }
            if (szam6 < legkisebb)
            {
                legkisebb = szam6;
            }
            Console.WriteLine("A legkisebb szám: {0}", legkisebb);

            //-- 7.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 7.feladat --");

            Console.WriteLine("Írja le a háromszög 3 oldalának a hosszát");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            int c = Convert.ToInt32(Console.ReadLine());

            if ((a + b) > c && (a + c) > b && (b + c) > a)
            {
                Console.WriteLine("Szerkeszthető a háromszög");
            }
            else
            {
                Console.WriteLine("Nem szerkeszthető háromszög");
            }

            //-- 8.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 8.feladat --");

            Console.WriteLine("Írjon le 2db egész számot");
            int szam8 = Convert.ToInt32(Console.ReadLine());
            int szam9 = Convert.ToInt32(Console.ReadLine());
            double szam10 = (szam8 + szam9) / 2;
            Console.WriteLine("A számtani közepük: {0}", szam10);

            //-- 9.feladat --//
            Console.WriteLine("");
            Console.WriteLine("-- 9.feladat --");
        }
    }
}
