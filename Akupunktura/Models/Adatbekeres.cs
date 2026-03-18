using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akupunktura.Models
{
    internal class Adatbekeres
    {
        public static Paciens PaciensBekerese()
        {
            Paciens paciens = new Paciens();

            Console.Write("Kérem a páciens azonosítóját: ");
            paciens.Azonosito = Console.ReadLine() ?? "";

            Console.WriteLine();
            Console.WriteLine("Adja meg a 12 energiacsatorna állapotát!");
            Console.WriteLine("1 = Normál");
            Console.WriteLine("2 = Túltengés");
            Console.WriteLine("3 = Hiány");
            Console.WriteLine();

            foreach (string csatornaNev in EnergiaCsatorna.Csatornak)
            {
                Allapot allapot = AllapotBekerese(csatornaNev);
                paciens.CsatornaAllapotok.Add(allapot);
            }

            return paciens;
        }

        private static Allapot AllapotBekerese(string csatornaNev)
        {
            while (true)
            {
                Console.Write($"{csatornaNev} állapota (1/2/3): ");
                string bekeres = Console.ReadLine() ?? "";

                switch (bekeres)
                {
                    case "1":
                        return Allapot.Normal;
                    case "2":
                        return Allapot.Tultenges;
                    case "3":
                        return Allapot.Hiany;
                    default:
                        Console.WriteLine("Hibás adat! Csak 1, 2 vagy 3 adható meg.");
                        break;
                }
            }
        }
    }
}
