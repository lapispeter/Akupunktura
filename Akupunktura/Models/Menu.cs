using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Akupunktura.Models
{
    internal class Menu
    {
        public static void Indit()
        {
            bool fut = true;

            while (fut)
            {
                Console.Clear();
                Console.WriteLine("=== AKUPUNKTÚRÁS DIAGNÓZIS PROGRAM ===");
                Console.WriteLine("1 - Új páciens felvitele");
                Console.WriteLine("2 - Adatok beolvasása");
                Console.WriteLine("0 - Kilépés");
                Console.Write("Kérem a választást: ");

                string valasztas = Console.ReadLine() ?? "";

                switch (valasztas)
                {
                    case "1":
                        UjPaciensFelvitele();
                        break;

                    case "2":
                        PaciensekListazasa();
                        break;

                    case "0":
                        fut = false;
                        break;

                    default:
                        Console.WriteLine("Hibás menüpont!");
                        Szunet();
                        break;
                }
            }
        }

        private static void UjPaciensFelvitele()
        {
            Console.Clear();
            Console.WriteLine("=== ÚJ PÁCIENS FELVITELE ===");
            Console.WriteLine();

            Paciens ujPaciens = Adatbekeres.PaciensBekerese();
            Fajlkezelo.Mentes(ujPaciens);

            Console.WriteLine();
            Console.WriteLine("Az adatok sikeresen elmentve a diagnozis.txt fájlba.");
            Szunet();
        }

        private static void PaciensekListazasa()
        {
            Console.Clear();
            Console.WriteLine("=== BEOLVASOTT PÁCIENSEK ===");
            Console.WriteLine();

            List<Paciens> paciensek = Beolvas.Beolvasas();

            if (paciensek.Count == 0)
            {
                Console.WriteLine("Nincs megjeleníthető adat.");
            }
            else
            {
                foreach (Paciens paciens in paciensek)
                {
                    Console.WriteLine($"Azonosító: {paciens.Azonosito}");

                    for (int i = 0; i < paciens.CsatornaAllapotok.Count; i++)
                    {
                        Console.WriteLine($"{EnergiaCsatorna.Csatornak[i]}: {paciens.CsatornaAllapotok[i]}");
                    }

                    Console.WriteLine();
                }
            }

            Szunet();
        }

        private static void Szunet()
        {
            Console.WriteLine();
            Console.WriteLine("Folytatáshoz nyomjon meg egy billentyűt...");
            Console.ReadKey();
        }
    }
}