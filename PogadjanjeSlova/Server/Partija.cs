using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    // Pišu: zajedno. Dogovorite se prije izmjene ovog fajla.
    // Podaci o igri koje dijele svi fajlovi na serveru.
    class Partija
    {
        public Igra Parametri { get; set; }
        public LogikaIgre Logika { get; set; }          // null dok igra ne počne
        public Socket Udp { get; set; }
        public List<Ucesnik> Igraci { get; set; } = new List<Ucesnik>();
        public List<EndPoint> Posmatraci { get; set; } = new List<EndPoint>();
    }

    // Jedan prijavljeni igrač, onako kako ga vidi server.
    class Ucesnik
    {
        public Igrac Podaci { get; set; }
        public Socket Tcp { get; set; }
        public EndPoint UdpAdresa { get; set; }         // IP adresa i port zajedno
        public bool Povezan { get; set; }
        public int Greske { get; set; }
        public int TacnaSlova { get; set; }
        public int BodoviPodrske { get; set; }
    }
}
