using System;

namespace Zajednicko
{

    // Podaci koje igrač šalje serveru pri prijavi preko TCP-a.
    [Serializable]
    public class Igrac
    {
        public string Ime { get; set; }
        public string KorisnickoIme { get; set; }

        public string IpAdresa { get; set; }
        public string TipPrijave { get; set; }
        public int Port { get; set; }
    }
}
