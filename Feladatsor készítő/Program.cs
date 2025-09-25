using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Feladatsor_készítő
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.lépés (select)------------------------------------
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("| Válassz az alábbi opciók közül: |");
            Console.WriteLine("| 1.Belépés        2.Regisztráció |");
            Console.WriteLine("-----------------------------------");
            int select = Convert.ToInt32(Console.ReadLine());

            //2.lépés (bejelentkezés)-----------------------------



            if (select == 1)
            {
                Console.WriteLine("Username: ");
                string user = Console.ReadLine();

                if (user == "admin")
                {
                    Console.WriteLine("admin");
                }
                else
                {
                    Console.WriteLine("Password:");
                    string password = Console.ReadLine();
                }
            }

            //2.lépés (regisztráció)-------------------------------
            else if (select == 2) 
            {
                Console.WriteLine("Username: ");
                string user = Console.ReadLine();
                Console.WriteLine("Password:");
                string password = Console.ReadLine();

                //Felhasználói fiók mentése
                int id = 1;
                string register = $"{id}|{user}|{password}";
            }
        }
    }
}
