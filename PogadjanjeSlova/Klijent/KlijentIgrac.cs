using System;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Klijent
{
    // Prijava igrača, petlja sa Select i slanje pokušaja.
    class KlijentIgrac
    {
        private Socket tcp;
        private Socket udp;
        private Igra igra;

        public void Pokreni()
        {
            string ime = Unesi("Ime: ");
            string korisnickoIme = Unesi("Korisnicko ime: ");
            IPAddress adresaServera = UnesiAdresuServera();

            tcp = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

            try
            {
                udp.Bind(new IPEndPoint(IPAddress.Any, 0));       
                tcp.Connect(new IPEndPoint(adresaServera, TcpPoruke.Port));

                PosaljiPrijavu(ime, korisnickoIme);
                PrimiParametre();
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Greska u vezi sa serverom: " + ex.SocketErrorCode);
            }

            tcp.Close();
            udp.Close();
        }

        private void PosaljiPrijavu(string ime, string korisnickoIme)
        {
            Igrac igrac = new Igrac();
            igrac.Ime = ime;
            igrac.KorisnickoIme = korisnickoIme;
            igrac.IpAdresa = ((IPEndPoint)tcp.LocalEndPoint).Address.ToString();
            igrac.Port = ((IPEndPoint)udp.LocalEndPoint).Port;
            igrac.TipPrijave = "igrac";

            TcpPoruke.Posalji(tcp, igrac);
            Console.WriteLine("Prijava je poslata. Cekaju se ostali igraci...");
        }

        private void PrimiParametre()
        {
            igra = TcpPoruke.Primi<Igra>(tcp);                    

            if (igra == null)
            {
                Console.WriteLine("Server je zatvorio vezu.");
                return;
            }

            Console.WriteLine("Igra pocinje!");
            Console.WriteLine("Rijec: " + new string('_', igra.DuzinaRijeci));
            Console.WriteLine("Dozvoljeno gresaka: " + igra.BrojDozvoljenihGresaka);
            Console.WriteLine("Trajanje: " + igra.Trajanje + " s");
            Console.WriteLine("UDP port servera: " + igra.UdpPort);
        }

        // Ponavlja pitanje dok unos nije ispravan. Znakovi ; i : odvajaju polja u UDP porukama.
        private string Unesi(string pitanje)
        {
            string unos = "";
            while (unos == "" || unos.Contains(";") || unos.Contains(":"))
            {
                Console.Write(pitanje);
                unos = Console.ReadLine().Trim();
            }
            return unos;
        }
        private IPAddress UnesiAdresuServera()
        {
            while (true)
            {
                Console.Write("IP adresa servera (Enter za ovaj racunar): ");
                string unos = Console.ReadLine().Trim();
                if (unos == "") return IPAddress.Loopback;

                IPAddress adresa;
                if (IPAddress.TryParse(unos, out adresa)) return adresa;
            }
        }
    }
}