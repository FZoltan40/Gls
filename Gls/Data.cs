using System;

namespace Gls
{
    internal class Data
    {
        public DateTime Datum { get; set; }
        public string Nev { get; set; }
        public int Km { get; set; }
        public int CsomagSzam { get; set; }
        public int Fogyasztas { get; set; }

        public Data(string sor)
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
