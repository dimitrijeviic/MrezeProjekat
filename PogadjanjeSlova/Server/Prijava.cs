using System;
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
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska pri prijemu: " + ex.Message);
                IzbaciIgraca(ucesnik, partija);
            }
        }

        private static void IzbaciIgraca(Ucesnik ucesnik, Partija partija)
        {
            ucesnik.Tcp.Close();
            partija.Igraci.Remove(ucesnik);
            Console.WriteLine("Klijent je prekinuo vezu.");
            IspisiPovezane(partija);
        }

        private static int BrojPrijavljenih(Partija partija)
        {
            return partija.Igraci.FindAll(i => i.Podaci != null).Count;
        }

        private static void IspisiPovezane(Partija partija)
        {
            Console.WriteLine("Aktivni igraci (" + BrojPrijavljenih(partija) + "/" + partija.BrojIgraca + "):");
            foreach (Ucesnik ucesnik in partija.Igraci)
            {
                if (ucesnik.Podaci != null)
                {
                    Console.WriteLine("  " + ucesnik.Podaci.Ime + " (" + ucesnik.Podaci.KorisnickoIme + "), " + ucesnik.UdpAdresa);
                }
            }
        }
    }
}