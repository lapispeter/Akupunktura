using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akupunktura.Models
{
    internal class Paciens
    {
        public string Azonosito { get; set; }
        public List<Allapot> CsatornaAllapotok { get; set; }

        public Paciens()
        {
            Azonosito = "";
            CsatornaAllapotok = new List<Allapot>();
        }

        public string SorraAlakit()
        {
            List<string> adatok = new List<string>();
            adatok.Add(Azonosito);

            foreach (Allapot allapot in CsatornaAllapotok)
            {
                adatok.Add(allapot.ToString());
            }

            return string.Join(";", adatok);
        }
    }
}
