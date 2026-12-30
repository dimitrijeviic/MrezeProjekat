namespace Server
{
    // Šta se desilo poslije jednog pokušaja.
    enum Ishod
    {
        Tacno,
        Pogresno,
        VecPokusano,
        PogresnaDuzina,
        PogodjenaRijec
    }

    // Piše: Luka
    // Tajna riječ, maska i provjera pokušaja. Ovdje nema mreže.
    class LogikaIgre
    {
        public Ishod Obradi(string unos)
        {
            // TODO (Faza 1)
            return Ishod.Pogresno;
        }
    }
}
