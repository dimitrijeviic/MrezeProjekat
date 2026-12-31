# Pogađanje slova

Projekat iz predmeta PRMuIS: mrežna igra u kojoj igrači pogađaju tajnu riječ, slovo po slovo ili cijelu odjednom. Igru vodi jedan server, a u njoj učestvuje više igrača i pasivnih posmatrača.

## Tim

| Ime i prezime | Broj indeksa |
| --- | --- |
| Luka Petković | PR 16/2024 |
| Ivan Dimitrijević | PR 3/2024 |

## Pravila igre

- Kada se prijavi dogovoreni broj igrača, server bira riječ i svima šalje njenu dužinu.
- Igrači pogađaju istovremeno. Jedan znak je pokušaj slova, a više znakova pokušaj cijele riječi.
- Greška je pogrešno slovo ili pogrešna riječ tačne dužine. Ponovljeno slovo i riječ pogrešne dužine ne računaju se kao greška.
- Igra se završava kada neko pogodi cijelu riječ, kada se otkriju sva slova, kada svi igrači potroše dozvoljene greške ili kada istekne vrijeme.
- Pobjednik je igrač koji je pogodio riječ. Ako je niko nije pogodio, pobjeđuje onaj sa više pogođenih slova.
- Posmatrač prati igru i može da pošalje bod podrške izabranom igraču.

## Skica sistema

Putanja do skice: [`docs/osnovna-skica.png`](docs/osnovna-skica.png)

![Osnovna skica sistema](docs/osnovna-skica.png)

## Komunikacija

| Protokol | Port | Namjena | Format |
| --- | --- | --- | --- |
| TCP | 15001 | prijava igrača i slanje parametara igre | 4 bajta dužine + serijalizovan objekat `Igrac` ili `Igra` |
| UDP | 15002 | tok igre, posmatrači, podrška i rezultati | tekst sa poljima odvojenim znakom `;` |

UDP poruke:

| Poruka | Ko šalje | Značenje | Primjer |
| --- | --- | --- | --- |
| `POKUSAJ` | igrač | slovo ili cijela riječ | `POKUSAJ;a` |
| `POSMATRAC` | posmatrač | prijava posmatrača | `POSMATRAC;Ana` |
| `PODRSKA` | posmatrač | bod podrške za igrača sa tim rednim brojem | `PODRSKA;2` |
| `STANJE` | server | trenutna riječ i preostale greške | `STANJE;_a___a;ivan:3;luka:2` |
| `BODOVI` | server | preostali bodovi podrške posmatrača | `BODOVI;4` |
| `INFO` | server | obavještenje jednom učesniku | `INFO;Slovo je već pokušano` |
| `KRAJ` | server | riječ, pobjednik i tabela bodova | `KRAJ;jabuka;ivan;ivan:1:da:0:0` |

Server i klijent rade na jednom tredu. Sve utičnice prati jedan poziv `Socket.Select`, pa nijedan igrač ne čeka drugog.

## Struktura rješenja

| Projekat | Tip | Namjena |
| --- | --- | --- |
| `Server` | Console App (.NET Framework) | prijava, pravila igre, bodovanje i slanje stanja |
| `Klijent` | Console App (.NET Framework) | aplikacija za igrača i posmatrača |
| `Zajednicko` | Class Library (.NET Framework) | klase i poruke koje koriste i server i klijent |

Riječi za igru nalaze se u fajlu `PogadjanjeSlova/Server/reci.txt`, po jedna u svakom redu.

## Pokretanje

Potrebni su Windows, .NET Framework 4.7.2 i Visual Studio.

1. Otvoriti `PogadjanjeSlova/PogadjanjeSlova.sln` i uraditi **Build Solution**.
2. Pokrenuti `Server.exe` i unijeti parametre igre.
3. Pokrenuti po jedan `Klijent.exe` za svakog igrača i posmatrača.
4. Na klijentu izabrati ulogu i unijeti ime.

`Server.exe` i `Klijent.exe` nalaze se u folderu `bin/Debug` svog projekta.
