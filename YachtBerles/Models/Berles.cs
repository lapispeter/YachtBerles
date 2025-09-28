using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace YachtBerles.Models
{
    internal class Berles
    {
        public int UgyfelId { get; set; }
        public int YachtId { get; set; }
        public DateTime BerlesKezdete { get; set; }
        public DateTime BerlesVege { get; set; }
        public int Napidij { get; set; }
        public string YachtNev { get; set; }
        public int TotalPrice => Napidij * (int)(BerlesVege - BerlesKezdete).TotalDays;


        public Berles(string sor)
        {
            var t = sor.Split(';');
            UgyfelId = int.Parse(t[0]);
            YachtId = int.Parse(t[1]);
            BerlesKezdete = Convert.ToDateTime(t[2]);
            BerlesVege = Convert.ToDateTime(t[3]);
            Napidij = int.Parse(t[4]);
            YachtNev = t[5];
        }

        public Berles(int ugyfelId, int yachtId, DateTime berlesKezdete, DateTime berlesVege, int napidij, string yachtNev)
        {
            UgyfelId = ugyfelId;
            YachtId = yachtId;
            BerlesKezdete = berlesKezdete;
            BerlesVege = berlesVege;
            Napidij = napidij;
            YachtNev = yachtNev;
        }

        public override string ToString()
        {
            return $"{UgyfelId}-{YachtId}-({BerlesKezdete:yyyy-MM-dd}-{BerlesVege:yyyy-MM-dd})";
        }
    }
}
