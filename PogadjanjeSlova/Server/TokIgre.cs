using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    // Obrada pokušaja i slanje novog stanja svima.
    static class TokIgre
    {
        public static void ObradiPokusaj(Partija partija, Ucesnik igrac, string unos)
        {
            if (partija.Logika.SveOtkriveno)
            {
                PosaljiInfo(partija, igrac, "Rijec je vec otkrivena.");
                return;
            }

            if (igrac.Greske >= partija.Parametri.BrojDozvoljenihGresaka)
            {
                PosaljiInfo(partija, igrac, "Potrosene su sve dozvoljene greske.");
                return;
            }

            Ishod ishod = partija.Logika.Obradi(unos);
            Console.WriteLine(igrac.Podaci.KorisnickoIme + ": " + unos + " -> " + ishod);

            switch (ishod)
            {
                case Ishod.VecPokusano:
                    PosaljiInfo(partija, igrac, "Slovo je vec pokusano.");
                    return;
                case Ishod.NijeSlovo:
                    PosaljiInfo(partija, igrac, "Dozvoljena su samo slova.");
                    return;
                case Ishod.PogresnaDuzina:
                    PosaljiInfo(partija, igrac, "Rijec mora da ima " + partija.Logika.Rijec.Length + " slova.");
                    return;
                case Ishod.Tacno:
                    igrac.TacnaSlova++;
                    break;
                case Ishod.PogodjenaRijec:
                    igrac.PogodioRijec = true;
                    break;
                case Ishod.Pogresno:
                    igrac.Greske++;
                    break;
            }

            PosaljiStanje(partija);
        }

        // STANJE;maska;igrac:preostale greske;...
        public static void PosaljiStanje(Partija partija)
        {
            List<string> polja = new List<string>();
            polja.Add(UdpPoruke.Stanje);
            polja.Add(partija.Logika.Maska);

            foreach (Ucesnik igrac in partija.Igraci)
            {
                int preostalo = partija.Parametri.BrojDozvoljenihGresaka - igrac.Greske;
                polja.Add(igrac.Podaci.KorisnickoIme + ":" + preostalo);
            }

            PosaljiSvima(partija, polja.ToArray());
        }

        public static void PosaljiSvima(Partija partija, string[] polja)
        {
            foreach (Ucesnik igrac in partija.Igraci)
            {
                if (igrac.Povezan) Posalji(partija, igrac.UdpAdresa, polja);
            }

            foreach (EndPoint posmatrac in partija.Posmatraci)
            {
                Posalji(partija, posmatrac, polja);
            }
        }

        private static void PosaljiInfo(Partija partija, Ucesnik igrac, string tekst)
        {
            Posalji(partija, igrac.UdpAdresa, UdpPoruke.Info, tekst);
        }

        // Greška kod jednog učesnika ne smije da prekine slanje ostalima.
        private static void Posalji(Partija partija, EndPoint kome, params string[] polja)
        {
            try
            {
                UdpPoruke.Posalji(partija.Udp, kome, polja);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Greska pri slanju na " + kome + ": " + ex.SocketErrorCode);
            }
        }
    }
}