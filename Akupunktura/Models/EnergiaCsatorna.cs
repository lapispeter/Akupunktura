using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akupunktura.Models
{
    internal enum Allapot
    {
        Normal,
        Tultenges,
        Hiany
    }

    internal static class EnergiaCsatorna
    {
        public static List<string> Csatornak = new List<string>
        {
            "Tüdő",
            "Vastagbél",
            "Gyomor",
            "Lép",
            "Szív",
            "Vékonybél",
            "Húgyhólyag",
            "Vese",
            "Vérerek ura",
            "Hármas melegítő",
            "Epehólyag",
            "Máj"
        };
    }
}
