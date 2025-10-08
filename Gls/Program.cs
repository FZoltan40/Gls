using System;
using System.Collections.Generic;
using System.IO;

namespace Gls
{
    internal class Program
    {
        static List<AutoAdatok> datas = new List<AutoAdatok>();
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("GLS.txt");

            while (sr.Peek() > -1)
            {
                AutoAdatok data = new AutoAdatok(sr.ReadLine());
                datas.Add(data);
            }

            sr.Close();

            foreach (var item in datas)
            {
                Console.WriteLine(item.Nev);
            }
        }
    }
}
