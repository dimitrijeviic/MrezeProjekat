using System;

namespace Klijent
{
    // Izbor uloge: igrač ili posmatrač.
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 - igrac");
            Console.WriteLine("2 - posmatrac");
            Console.Write("Izaberi ulogu: ");
            string izbor = Console.ReadLine();

            if (izbor == "2")
                new KlijentPosmatrac().Pokreni();
            else
                new KlijentIgrac().Pokreni();

            Console.WriteLine("Pritisni bilo koji taster za kraj.");
            Console.ReadKey();
        }
    }
}