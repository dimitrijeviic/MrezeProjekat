
using System;

namespace Zajednicko
{
    // Parametri igre koje server šalje igraču preko TCP-a.
    [Serializable]
    public class Igra
    {
        public string ImePrvog { get; set; }
        public string ImeDrugog { get; set; }
        public int Trajanje { get; set; }                
        public int DuzinaRijeci { get; set; }
        public int BrojDozvoljenihGresaka { get; set; }
        public int UdpPort { get; set; }                 
    }
}