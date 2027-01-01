using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    
    static class Prijava
    {
       
        public static void PrihvatiVezu(Socket tcpServer, Partija partija)
        {
            try
            {
                Socket veza = tcpServer.Accept();

                if (partija.Logika != null || partija.Igraci.Count >= partija.BrojIgraca)
                {
                    Console.WriteLine("Veza odbijena, sva mesta su popunjena: " + veza.RemoteEndPoint);
                    veza.Close();
                    return;
                }

                veza.Blocking = false;
                partija.Igraci.Add(new Ucesnik { Tcp = veza, Povezan = true });
                Console.WriteLine("Nova veza: " + veza.RemoteEndPoint);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Greska pri prihvatanju veze: " + ex.Message);
            }
        }

        
        public static void PrimiOdIgraca(Socket veza, Partija partija)
        {
            Ucesnik ucesnik = partija.Igraci.Find(i => i.Tcp == veza);

            try
            {
                Igrac podaci = TcpPoruke.Primi<Igrac>(veza);

                if (podaci == null)
                {
                    IzbaciIgraca(ucesnik, partija);
                    return;
                }

                if (ucesnik.Podaci != null)
                {
                    return;     // već je prijavljen
                }

               
                IPAddress ip = ((IPEndPoint)veza.RemoteEndPoint).Address;
                podaci.IpAdresa = ip.ToString();
                ucesnik.Podaci = podaci;
                ucesnik.UdpAdresa = new IPEndPoint(ip, podaci.Port);

                Console.WriteLine("Prijavljen igrac: " + podaci.KorisnickoIme);
                IspisiPovezane(partija);

                if (BrojPrijavljenih(partija) == partija.BrojIgraca)
                {
                    ZapocniPartiju(partija);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska pri prijemu: " + ex.Message);
                IzbaciIgraca(ucesnik, partija);
            }
        }
        // Bira reč i svim igračima šalje parametre igre.
        private static void ZapocniPartiju(Partija partija)
        {
            string putanja = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reci.txt");
            string[] reci = File.ReadAllLines(putanja);
            string rec = reci[new Random().Next(reci.Length)];
            partija.Logika = new LogikaIgre(rec);

            partija.Parametri.ImePrvog = partija.Igraci[0].Podaci.Ime;
            partija.Parametri.ImeDrugog = partija.Igraci[1].Podaci.Ime;
            partija.Parametri.DuzinaRijeci = partija.Logika.Rijec.Length;

            Console.WriteLine("Svi igraci su prijavljeni, igra pocinje.");
            Console.WriteLine("Rec: " + partija.Logika.Rijec + ", pocetno stanje: " + partija.Logika.Maska);

            foreach (Ucesnik ucesnik in partija.Igraci)
            {
                try
                {
                    TcpPoruke.Posalji(ucesnik.Tcp, partija.Parametri);
                }
                catch (SocketException ex)
                {
                    Console.WriteLine("Greska pri slanju parametara: " + ex.Message);
                }
            }
        }

        // Pre početka briše igrača, a u toku igre ga samo označi kao nepovezanog.
        private static void IzbaciIgraca(Ucesnik ucesnik, Partija partija)
        {
            ucesnik.Tcp.Close();
            ucesnik.Povezan = false;

            if (partija.Logika == null)
            {
                partija.Igraci.Remove(ucesnik);
            }

            Console.WriteLine("Klijent je prekinuo vezu.");
            IspisiPovezane(partija);
        }

        private static int BrojPrijavljenih(Partija partija)
        {
            return partija.Igraci.FindAll(i => i.Podaci != null && i.Povezan).Count;
        }

        private static void IspisiPovezane(Partija partija)
        {
            Console.WriteLine("Aktivni igraci (" + BrojPrijavljenih(partija) + "/" + partija.BrojIgraca + "):");
            foreach (Ucesnik ucesnik in partija.Igraci)
            {
                if (ucesnik.Podaci != null && ucesnik.Povezan)
                {
                    Console.WriteLine("  " + ucesnik.Podaci.Ime + " (" + ucesnik.Podaci.KorisnickoIme + "), " + ucesnik.UdpAdresa);
                }
            }
        }
    }
}