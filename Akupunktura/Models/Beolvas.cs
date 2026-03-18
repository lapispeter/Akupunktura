using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akupunktura.Models
{
    internal class Beolvas
    {
        private static string fajlNev = "diagnozis.txt";

        public static List<Paciens> Beolvasas()
        {
            List<Paciens> paciensek = new List<Paciens>();

            if (!File.Exists(fajlNev))
            {
                Console.WriteLine("A fájl még nem létezik!");
                return paciensek;
            }

            string[] sorok = File.ReadAllLines(fajlNev);

            foreach (string sor in sorok)
            {
                Paciens p = SorFeldolgoz(sor);
                paciensek.Add(p);
            }

            return paciensek;
        }

        private static Paciens SorFeldolgoz(string sor)
        {
            string[] darabok = sor.Split(';');

            Paciens paciens = new Paciens();

            // 1️⃣ Azonosító
            paciens.Azonosito = darabok[0];

            // 2️⃣ Állapotok
            for (int i = 1; i < darabok.Length; i++)
            {
                Allapot allapot = (Allapot)Enum.Parse(typeof(Allapot), darabok[i]);
                paciens.CsatornaAllapotok.Add(allapot);
            }

            return paciens;
        }
    }
}
