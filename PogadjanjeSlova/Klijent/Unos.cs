using System;

namespace Klijent
{
    // Čita samo tastere koji su već pritisnuti i nikad ne čeka.
    class Unos
    {
        private string otkucano = "";

        public string Otkucano
        {
            get { return otkucano; }
        }

        // Vraća otkucani tekst poslije tastera Enter, a do tada null.
        public string Procitaj()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKeyInfo taster = Console.ReadKey(true);

                if (taster.Key == ConsoleKey.Enter)
                {
                    string gotovo = otkucano;
                    otkucano = "";
                    Console.WriteLine();
                    return gotovo;
                }
                if (taster.Key == ConsoleKey.Backspace)
                {
                    if (otkucano.Length > 0)
                    {
                        otkucano = otkucano.Substring(0, otkucano.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(taster.KeyChar) && taster.KeyChar != ';' && otkucano.Length < 30)
                {
                    otkucano += taster.KeyChar;
                    Console.Write(taster.KeyChar);
                }
            }

            return null;
        }
    }
}