using System;
using System.Collections.Generic;
using Zajednicko;

namespace Klijent
{
    // Ispis stanja igre i završne tabele.
    static class Prikaz
    {
        public static void Pocetak(Igra igra, string otkucano)
        {
            ObrisiRed(otkucano);
            Console.WriteLine("Igra pocinje!");
            Console.WriteLine("Dozvoljeno gresaka: " + igra.BrojDozvoljenihGresaka);
            Console.WriteLine("Trajanje: " + igra.Trajanje + " s");
            Console.WriteLine("Rijec: " + SaRazmacima(new string('_', igra.DuzinaRijeci)));
            Console.WriteLine("Unesi slovo ili cijelu rijec, pa pritisni Enter.");
            Console.Write("> " + otkucano);
        }

        // Ispisuje poruku servera, a zatim vraća ono što je igrač do tada otkucao.
        public static void Poruka(string[] polja, string otkucano)
        {
            ObrisiRed(otkucano);
            if (polja[0] == UdpPoruke.Stanje)
                Stanje(polja);
            else if (polja[0] == UdpPoruke.Info)
                Console.WriteLine("! " + polja[1]);
            Console.Write("> " + otkucano);
        }

        // STANJE;_a___a;ivan:3;luka:2
        private static void Stanje(string[] polja)
        {
            List<string> greske = new List<string>();
            for (int i = 2; i < polja.Length; i++)
            {
                greske.Add(polja[i].Replace(":", " "));
            }
            Console.WriteLine("Rijec: " + SaRazmacima(polja[1]) + "   Preostale greske: " + string.Join(", ", greske));
        }

        // Briše red u kome igrač kuca, da se poruka servera ne pomiješa sa unosom.
        private static void ObrisiRed(string otkucano)
        {
            Console.Write("\r" + new string(' ', otkucano.Length + 2) + "\r");
        }
        private static string SaRazmacima(string rijec)
        {
            return string.Join(" ", rijec.ToCharArray());
        }
    }
}