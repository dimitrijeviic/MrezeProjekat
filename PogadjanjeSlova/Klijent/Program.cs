using System;

namespace Klijent
{

    // Izbor uloge: igrač ili posmatrač.
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Klijent je pokrenut.");

            LogikaIgre igra = new LogikaIgre("jabuka");
            while (!igra.SveOtkriveno)
            {
                Console.WriteLine(igra.Maska);
                Console.Write("Slovo ili rijec: ");
                Ishod ishod = igra.Obradi(Console.ReadLine());
                Console.WriteLine(ishod);
            }
            Console.WriteLine("Pogodjeno: " + igra.Rijec);

            Console.WriteLine("Pritisni bilo koji taster za kraj.");
            Console.ReadKey();
        }
    }
}
