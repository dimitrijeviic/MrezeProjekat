using System.Collections.Generic;

namespace Server
{
    enum Ishod
    {
        Tacno,
        Pogresno,
        VecPokusano,
        NijeSlovo,
        PogresnaDuzina,
        PogodjenaRijec
    }

    // Tajna riječ, maska i provjera pokušaja. Ovdje nema mreže.
    class LogikaIgre
    {
        private List<char> pokusanaSlova = new List<char>();

        public string Rijec { get; private set; }
        public string Maska { get; private set; }         

        public LogikaIgre(string rijec)
        {
            Rijec = rijec.Trim().ToLower();
            Maska = new string('_', Rijec.Length);
        }

        public bool SveOtkriveno
        {
            get { return Maska == Rijec; }
        }

        // Jedan znak je pokušaj slova, sve ostalo je pokušaj cijele riječi.
        public Ishod Obradi(string unos)
        {
            unos = unos.Trim().ToLower();

            if (unos.Length == 1)
                return ObradiSlovo(unos[0]);

            return ObradiRijec(unos);
        }

        private Ishod ObradiSlovo(char slovo)
        {
            if (!char.IsLetter(slovo)) return Ishod.NijeSlovo;
            if (pokusanaSlova.Contains(slovo)) return Ishod.VecPokusano;

            pokusanaSlova.Add(slovo);

            if (Rijec.IndexOf(slovo) == -1) return Ishod.Pogresno;

            // Otkrij slovo na svim mjestima na kojima se nalazi.
            char[] nova = Maska.ToCharArray();
            for (int i = 0; i < Rijec.Length; i++)
            {
                if (Rijec[i] == slovo) nova[i] = slovo;
            }
            Maska = new string(nova);

            return Ishod.Tacno;
        }

        private Ishod ObradiRijec(string rijec)
        {
            if (rijec.Length != Rijec.Length) return Ishod.PogresnaDuzina;
            if (rijec != Rijec) return Ishod.Pogresno;

            Maska = Rijec;
            return Ishod.PogodjenaRijec;
        }
    }
}