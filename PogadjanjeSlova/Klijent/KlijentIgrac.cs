using System;
using System.Collections.Generic;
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
        private Igra igra;                       // null dok igra ne počne
        private IPAddress adresaServera;
        private EndPoint udpServer;
        private Unos unos = new Unos();
        private bool kraj = false;

        public void Pokreni()
        {
            string ime = Unesi("Ime: ");
            string korisnickoIme = Unesi("Korisnicko ime: ");
            adresaServera = UnesiAdresuServera();

            tcp = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

            try
            {
                udp.Bind(new IPEndPoint(IPAddress.Any, 0));
                tcp.Connect(new IPEndPoint(adresaServera, TcpPoruke.Port));

                PosaljiPrijavu(ime, korisnickoIme);

                tcp.Blocking = false;
                udp.Blocking = false;
                Petlja();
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

        // Jedna petlja prati UDP, TCP i tastaturu.
        private void Petlja()
        {
            while (!kraj)
            {
                List<Socket> checkRead = new List<Socket>();
                checkRead.Add(udp);
                checkRead.Add(tcp);

                Socket.Select(checkRead, null, null, 50000);      // čeka najviše 0,05 s

                if (checkRead.Contains(udp)) PrimiUdp();
                if (checkRead.Contains(tcp)) PrimiTcp();

                string pokusaj = unos.Procitaj();
                if (pokusaj != null) PosaljiPokusaj(pokusaj);
            }
        }

        // Preko TCP-a stižu parametri igre, a kasnije samo prekid veze.
        private void PrimiTcp()
        {
            Igra primljena = null;
            try
            {
                primljena = TcpPoruke.Primi<Igra>(tcp);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Greska u vezi sa serverom: " + ex.SocketErrorCode);
            }
            if (primljena == null)
            {
                Console.WriteLine("Server je zatvorio vezu.");
                kraj = true;
                return;
            }
            igra = primljena;
            udpServer = new IPEndPoint(adresaServera, igra.UdpPort);
            Prikaz.Pocetak(igra, unos.Otkucano);
        }

        private void PrimiUdp()
        {
            try
            {
                EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                string[] polja = UdpPoruke.Primi(udp, ref posiljalac);
                Prikaz.Poruka(polja, unos.Otkucano);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Greska pri UDP prijemu: " + ex.SocketErrorCode);
            }
        }

        private void PosaljiPokusaj(string pokusaj)
        {
            if (igra == null)
            {
                Console.WriteLine("Igra jos nije pocela.");
                return;
            }
            if (pokusaj.Trim() != "")
            {
                UdpPoruke.Posalji(udp, udpServer, UdpPoruke.Pokusaj, pokusaj.Trim());
            }
            Console.Write("> ");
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