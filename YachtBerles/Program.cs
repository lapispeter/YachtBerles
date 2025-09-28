using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using YachtBerles.Models;

namespace YachtBerles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1 feladat a csv file beolvasása listába Berles osztály pédányaival

            var berles = new List<Berles>();


            var sorok = File.ReadAllLines("yacht_berlesek_2024.csv").Skip(1);
            foreach (var sor in sorok)
            {
                berles.Add(new Berles(sor));
            }


            //2 feladat Havi bevétel kiszámítása
            int ho = BekerSzam(1, 12);
            int osszeg = HoPerOsszeg(berles,ho);

            Console.Clear();

            Console.WriteLine("2. feladat:");
            Console.WriteLine("A kiválasztott "+ho+". hónapban: "+osszeg+" volt a teljes bevétel.");


            //3 feladat Éves bevétel kiszámítása

            int evesOsszeg = berles.Sum(x => x.TotalPrice);

            Console.WriteLine();
            Console.WriteLine("3. feladat:");
            Console.WriteLine("A 2024-es évben a teljes bevétel: "+evesOsszeg+" volt.");

            //4 feladat Legdrágább bérlés kiírása
            var legdragabb = berles.OrderByDescending(x => x.TotalPrice).First();
            
            var yachtNev = legdragabb.YachtNev;
            var berlesKezdete = legdragabb.BerlesKezdete;
            var berlesVege = legdragabb.BerlesVege;
            var totalPrice = legdragabb.TotalPrice;

            Console.WriteLine();
            Console.WriteLine("4. feladat:");
            Console.WriteLine("A legdrágább bérlés: "+legdragabb+" "+totalPrice);

            //5. feladat hány yacht volt 2024-ben
            var yachtok = berles.Select(x => x.YachtNev).Distinct().Count();
            Console.WriteLine();
            Console.WriteLine("5. feladat:");
            Console.WriteLine("2024-ben "+yachtok+" különböző yacht volt.");

            //6. feladat a legnépszerűbb yacht
            var legnepszerubb = berles.GroupBy(x => x.YachtNev).OrderByDescending(x => x.Count()).First();
            var legnepszerubbNev = legnepszerubb.Key;
            var legnepszerubbDarab = legnepszerubb.Count();
            Console.WriteLine();
            Console.WriteLine("6. feladat:");
            Console.WriteLine("A legnépszerűbb yacht: "+legnepszerubbNev+" "+legnepszerubbDarab+" bérléssel.");

            //7. feladat átlagos bérlési idő napban
            var atlagosBerlesiIdo = berles.Average(x => (x.BerlesVege - x.BerlesKezdete).TotalDays);
            Console.WriteLine();
            Console.WriteLine("7. feladat:");
            Console.WriteLine("Az átlagos bérlési idő: "+Math.Round(atlagosBerlesiIdo,2)+" nap.");

        }

        static int BekerSzam(int min, int max)
        {
            int szam;
            while (true)
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Write($"Adj meg egy számot a 2. feladathoz {min} és {max} között: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out szam) && szam >= min && szam <= max)
                {
                    return szam;  
                }

            }
        }

        static int HoPerOsszeg(List<Berles> berlesek, int ho)
        {
            int honap = ho;
            var honapok = berlesek.Where(x => x.BerlesKezdete.Month == ho);
            var osszeg = honapok.Sum(x => x.TotalPrice);

            return osszeg;
        }

    }
}
