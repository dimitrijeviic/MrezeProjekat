using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Zajednicko
{
    // UDP poruka je tekst: VRSTA;polje;polje
    public static class UdpPoruke
    {
        // Stalan UDP port servera, da posmatrač zna gdje da se javi.
        public const int Port = 15002;

        // Klijent šalje serveru
        public const string Pokusaj = "POKUSAJ";
        public const string Posmatrac = "POSMATRAC";
        public const string Podrska = "PODRSKA";

        // Server šalje klijentima
        public const string Stanje = "STANJE";
        public const string Bodovi = "BODOVI";
        public const string Info = "INFO";
        public const string Kraj = "KRAJ";

        public static void Posalji(Socket udp, EndPoint kome, params string[] polja)
        {
            string tekst = string.Join(";", polja);
            byte[] bajtovi = Encoding.UTF8.GetBytes(tekst);
            udp.SendTo(bajtovi, kome);
        }

        public static string[] Primi(Socket udp, ref EndPoint odKoga)
        {
            byte[] bafer = new byte[2048];
            int brBajta = udp.ReceiveFrom(bafer, ref odKoga);
            string tekst = Encoding.UTF8.GetString(bafer, 0, brBajta);
            return tekst.Split(';');
        }
    }
}