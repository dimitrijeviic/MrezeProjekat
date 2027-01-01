using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    // Parametri igre, utičnice i glavna petlja sa Select.
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Server je pokrenut.");

            Partija partija = new Partija();
            partija.BrojIgraca = UcitajBroj("Broj igraca: ", 2);
            partija.Parametri = new Igra();
            partija.Parametri.Trajanje = UcitajBroj("Trajanje igre u sekundama: ", 1);
            partija.Parametri.BrojDozvoljenihGresaka = UcitajBroj("Broj dozvoljenih gresaka: ", 1);
            partija.Parametri.UdpPort = UdpPoruke.Port;

            Socket tcpServer = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            tcpServer.Bind(new IPEndPoint(IPAddress.Any, TcpPoruke.Port));
            tcpServer.Listen(10);
            tcpServer.Blocking = false;

            partija.Udp = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            partija.Udp.Bind(new IPEndPoint(IPAddress.Any, UdpPoruke.Port));
            partija.Udp.Blocking = false;

            Console.WriteLine("Cekam igrace na TCP portu " + TcpPoruke.Port + "...");

            while (!KrajIgre.JeLiKraj(partija))
            {
                // Lista se pravi iznova, jer Select u njoj ostavi samo spremne utičnice.
                List<Socket> checkRead = new List<Socket>();
                checkRead.Add(tcpServer);
                checkRead.Add(partija.Udp);
                foreach (Ucesnik igrac in partija.Igraci)
                {
                    if (igrac.Povezan)
                    {
                        checkRead.Add(igrac.Tcp);
                    }
                }

                Socket.Select(checkRead, null, null, 1000000);

                foreach (Socket spremna in checkRead)
                {
                    if (spremna == tcpServer)
                    {
                        Prijava.PrihvatiVezu(tcpServer, partija);
                    }
                    else if (spremna == partija.Udp)
                    {
                        PrimiUdp(partija);
                    }
                    else
                    {
                        Prijava.PrimiOdIgraca(spremna, partija);
                    }
                }
            }

            KrajIgre.Zavrsi(partija);

            foreach (Ucesnik igrac in partija.Igraci)
            {
                igrac.Tcp.Close();
            }
            tcpServer.Close();
            partija.Udp.Close();

            Console.WriteLine("Pritisni bilo koji taster za kraj.");
            Console.ReadKey();
        }

        // Prima UDP poruku i po adresi pošiljaoca nalazi igrača.
        static void PrimiUdp(Partija partija)
        {
            try
            {
                EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                string[] polja = UdpPoruke.Primi(partija.Udp, ref posiljalac);

                Ucesnik igrac = partija.Igraci.Find(i => posiljalac.Equals(i.UdpAdresa));

                if (partija.Logika != null && igrac != null && polja.Length == 2 && polja[0] == UdpPoruke.Pokusaj)
                {
                    TokIgre.ObradiPokusaj(partija, igrac, polja[1]);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Greska pri UDP prijemu: " + ex.SocketErrorCode);
            }
        }

        // Ponavlja pitanje dok se ne unese ispravan broj.
        static int UcitajBroj(string pitanje, int najmanji)
        {
            int broj;
            Console.Write(pitanje);
            while (!int.TryParse(Console.ReadLine(), out broj) || broj < najmanji)
            {
                Console.Write("Unesi ceo broj, najmanje " + najmanji + ": ");
            }
            return broj;
        }
    }
}