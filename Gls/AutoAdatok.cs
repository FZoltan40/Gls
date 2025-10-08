using System;

namespace Gls
{
    internal class AutoAdatok
    {
        public DateTime Datum { get; }
        public string Nev { get; }
        public int Km { get; }
        public int CsomagSzam { get; }
        public int Fogyasztas { get; }

        public AutoAdatok(string sor)
        {
            string[] darabol = sor.Split(';');
            Datum = Convert.ToDateTime(darabol[0]);
            Nev = darabol[1];
            Km = Convert.ToInt32(darabol[2]);
            CsomagSzam = Convert.ToInt32(darabol[3]);
            Fogyasztas = Convert.ToInt32(darabol[4]);
        }
    }
}
