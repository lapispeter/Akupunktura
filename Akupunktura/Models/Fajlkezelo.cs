using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akupunktura.Models
{
    internal class Fajlkezelo
    {
        private static string fajlNev = "diagnozis.txt";

        public static void Mentes(Paciens paciens)
        {
            File.AppendAllText(fajlNev, paciens.SorraAlakit() + Environment.NewLine);
        }
    }
}
