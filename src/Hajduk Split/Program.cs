public class Program
{
    public static void Main()
    {
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        string logoPutanja = Path.Combine(dataDir, "logo.txt");        
        bool logoPrikazan = false;

        if (!logoPrikazan)
        {
            AsciiArtPrinter.PrintAsciiArt(logoPutanja);
            logoPrikazan = true;
        }

        string putanjaZaposlenici = Path.Combine(dataDir, "zaposlenici.txt");
        List<Zaposlenik> nizZaposlenika = UcitajZaposlenikeIzDatoteke(putanjaZaposlenici);

        string putanjaIgraci = Path.Combine(dataDir, "igraci.txt");        
        List<Igrac> nizIgraca = UcitajIgraceIzDatoteke(putanjaIgraci);

        string putanjaUtakmice = Path.Combine(dataDir, "rezultati.txt");

        string putanjaUlaznice = Path.Combine(dataDir, "ulaznice.txt");
        List<Ulaznica> nizUlaznica = UcitajUlazniceIzDatoteke(putanjaUlaznice);

        string putanjaSponzori = Path.Combine(dataDir, "sponzori.txt");
        List<Sponzor> nizSponzora = UcitajSponzoreIzDatoteke(putanjaSponzori);

        Console.WriteLine("---------------------------------------<Dobrodošli!>----------------------------------------\n\n");

        bool nastavakRada = true;
        while (nastavakRada)
        {
            Console.WriteLine("\nUnesite broj za željenu informaciju (2023. godina).\n" +
                "\n1. Popis momčadi\n" +
                "2. Zaposlenici kluba\n" +
                "3. Podaci o utakmicama\n" +
                "4. Prihod od ulaznica\n" +
                "5. Prihod od sponzora \n" +
                "6. Prihodi i rashodi po mjesecu\n" +
                "7. Prosječni prihodi i rashodi po mjesecu\n" +
                "8. Upravljanje igracima\n"+
                "9. Upravljanje zaposlenicima\n"+
                "10. Kraj rada");

            Console.WriteLine();

            int unos = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch (unos)
            {
                case 1:
                    IspisiIgrace(nizIgraca);
                    break;
                case 2:
                    IspisiZaposlenike(nizZaposlenika);
                    break;
                case 3:
                    PrikaziUtakmice(putanjaUtakmice);
                    break;
                case 4:
                    PrikaziPrihodOdUlaznica(nizUlaznica);
                    break;
                case 5:
                    PrikazPrihodaOdSponzora(nizSponzora);
                    break;
                case 6:
                    PrikazPrihodaRashodaZaMjesecDobitkaGubitka(nizSponzora, nizUlaznica, nizZaposlenika, nizIgraca);
                    break;
                case 7:
                    PrikazProsjecnihPrihodaRashoda(nizSponzora, nizUlaznica, nizZaposlenika, nizIgraca);                 
                    break;
                case 8:
                    UpravljanjeIgracima(nizIgraca);
                    break;
                case 9:
                    UpravljanjeZaposlenicima(nizZaposlenika);
                    break;
                case 10:
                    nastavakRada = false;
                    break;
                default:
                    Console.WriteLine("Pogresan unos");
                    break;
            }
        }
    }

    static List<Igrac> UcitajIgraceIzDatoteke(string putanjaIgraci)
    {
        List<Igrac> igraci = new List<Igrac>();

        foreach (string linija in File.ReadAllLines(putanjaIgraci))
        {
            string[] dijelovi = linija.Split(",");

            igraci.Add(new Igrac(dijelovi[0], Convert.ToInt32(dijelovi[1])));
        }

        return igraci;
    }

    static void IspisiIgrace(List<Igrac> igraci)
    {
        foreach (Igrac igrac in igraci)
        {
            Console.WriteLine(igrac.ToString());
        }
    }

    static void DodajIgraca(List<Igrac> igraci)
    {
        Console.WriteLine("Unesite ime novog igrača:");
        string ime = Console.ReadLine();

        Console.WriteLine("Unesite mjesečnu plaću novog igrača:");
        int placa = Convert.ToInt32(Console.ReadLine());

        igraci.Add(new Igrac(ime, placa));

        SpremiIgraceUDatoteku("C:\\Users\\Duje\\Desktop\\Hajduk Split\\igraci.txt", igraci);

        Console.WriteLine("Novi igrač dodan.");
    }

    static void ObrisiIgraca(List<Igrac> igraci)
    {
        Console.WriteLine("Unesite ime igraca kojeg želite izbrisati:");
        string ime = Console.ReadLine();

        Igrac igracZaBrisanje = igraci.FirstOrDefault(z => z.Ime == ime);

        if (igracZaBrisanje != null)
        {
            igraci.Remove(igracZaBrisanje);
            Console.WriteLine("Igrac obrisan.");

            SpremiIgraceUDatoteku("C:\\Users\\Duje\\Desktop\\Hajduk Split\\igraci.txt", igraci);
        }
        else
        {
            Console.WriteLine("Igrac nije pronađen.");
        }
    }

    static void SpremiIgraceUDatoteku(string putanjaIgraci, List<Igrac> igraci)
    {
        List<string> linije = new List<string>();
        foreach (var igrac in igraci)
        {
            linije.Add($"{igrac.Ime},{igrac.MjesecnaPlaca}");
        }

        File.WriteAllLines(putanjaIgraci, linije);

        Console.WriteLine("Igrači uspješno spremljeni u datoteku.");
    }

    static void AzurirajMjesecnuPlacuIgraca(List<Igrac> igraci)
    {
        Console.WriteLine("Unesite ime igrača čiju plaću želite ažurirati:");
        string ime = Console.ReadLine();

        Igrac igracZaAzuriranje = igraci.FirstOrDefault(i => i.Ime == ime);

        if (igracZaAzuriranje != null)
        {
            Console.WriteLine("Unesite novu mjesečnu plaću:");
            int novaPlaca = Convert.ToInt32(Console.ReadLine());

            igracZaAzuriranje.MjesecnaPlaca = novaPlaca;

            SpremiIgraceUDatoteku("C:\\Users\\Duje\\Desktop\\Hajduk Split\\igraci.txt", igraci);

            Console.WriteLine("Mjesečna plaća igrača ažurirana.");
        }
        else
        {
            Console.WriteLine("Igrač nije pronađen.");
        }
    }

    static void UpravljanjeIgracima(List<Igrac> igraci)
    {
        bool nastavakUpravljanja = true;

        while (nastavakUpravljanja)
        {
            Console.WriteLine("\nOdaberite opciju za upravljanje igračima:\n");
            Console.WriteLine("1. Dodaj igrača");
            Console.WriteLine("2. Obriši igrača");
            Console.WriteLine("3. Ažuriraj mjesečnu plaću igrača");
            Console.WriteLine("4. Povratak");

            Console.WriteLine();

            int unos = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch (unos)
            {
                case 1:
                    DodajIgraca(igraci);
                    break;
                case 2:
                    ObrisiIgraca(igraci);
                    break;
                case 3:
                    AzurirajMjesecnuPlacuIgraca(igraci);
                    break;
                case 4:
                    nastavakUpravljanja = false;
                    break;
                default:
                    Console.WriteLine("Pogrešan unos. Molimo pokušajte ponovno.");
                    break;
            }
        }
    }

    static List<Zaposlenik> UcitajZaposlenikeIzDatoteke(string putanjaZaposlenici)
    {
        List<Zaposlenik> zaposlenici = new List<Zaposlenik>();

        foreach (string linija in File.ReadAllLines(putanjaZaposlenici))
        {
            string[] dijelovi = linija.Split(",");

            zaposlenici.Add(new Zaposlenik(dijelovi[0], Convert.ToInt32(dijelovi[1])));
        }

        return zaposlenici;
    }

    static void IspisiZaposlenike(List<Zaposlenik> zaposlenici)
    {
        foreach (Zaposlenik zaposlenik in zaposlenici)
        {
            Console.WriteLine(zaposlenik.ToString());
        }
    }

    static void DodajZaposlenika(List<Zaposlenik> zaposlenici)
    {
        Console.WriteLine("Unesite ime novog zaposlenika:");
        string ime = Console.ReadLine();

        Console.WriteLine("Unesite mjesečnu plaću novog zaposlenika:");
        int placa = Convert.ToInt32(Console.ReadLine());

        zaposlenici.Add(new Zaposlenik(ime, placa));

        SpremiZaposlenikeUdatoteku("C:\\Users\\Duje\\Desktop\\Hajduk Split\\zaposlenici.txt", zaposlenici);

        Console.WriteLine("Novi zaposlenik dodan.");
    }

    static void ObrisiZaposlenika(List<Zaposlenik> zaposlenici)
    {
        Console.WriteLine("Unesite ime zaposlenika kojeg želite izbrisati:");
        string ime = Console.ReadLine();

        Zaposlenik zaposlenikZaBrisanje = zaposlenici.FirstOrDefault(z => z.Ime == ime);

        if (zaposlenikZaBrisanje != null)
        {
            zaposlenici.Remove(zaposlenikZaBrisanje);
            Console.WriteLine("Zaposlenik obrisan.");

            SpremiZaposlenikeUdatoteku("C:\\Users\\Duje\\Desktop\\Hajduk Split\\zaposlenici.txt", zaposlenici);
        }
        else
        {
            Console.WriteLine("Zaposlenik nije pronađen.");
        }
    }

    static void AzurirajMjesecnuPlacuZaposlenika(List<Zaposlenik> zaposlenici)
    {
        Console.WriteLine("Unesite ime zaposlenika čiju plaću želite ažurirati:");
        string ime = Console.ReadLine();

        Zaposlenik zaposlenikZaAzuriranje = null;

        foreach (var zaposlenik in zaposlenici)
        {
            if (zaposlenik.Ime == ime)
            {
                zaposlenikZaAzuriranje = zaposlenik;
                break;
            }
        }

        if (zaposlenikZaAzuriranje != null)
        {
            Console.WriteLine("Unesite novu mjesečnu plaću:");
            int novaPlaca = Convert.ToInt32(Console.ReadLine());

            zaposlenikZaAzuriranje.MjesecnaPlaca = novaPlaca;

            SpremiZaposlenikeUdatoteku("C:\\Users\\Duje\\Desktop\\Hajduk Split\\zaposlenici.txt", zaposlenici);

            Console.WriteLine("Mjesečna plaća ažurirana.");
        }
        else
        {
            Console.WriteLine("Zaposlenik nije pronađen.");
        }
    }

    static void SpremiZaposlenikeUdatoteku(string putanjaZaposlenici, List<Zaposlenik> nizZaposlenika)
    {
        List<string> linije = new List<string>();
        foreach (var zaposlenik in nizZaposlenika)
        {
            linije.Add($"{zaposlenik.Ime},{zaposlenik.MjesecnaPlaca}");
        }

        File.WriteAllLines(putanjaZaposlenici, linije);

        Console.WriteLine("Zaposlenici uspješno spremljeni u datoteku.");
    }

    static void UpravljanjeZaposlenicima(List<Zaposlenik> zaposlenici)
    {
        bool nastavakUpravljanja = true;

        while (nastavakUpravljanja)
        {
            Console.WriteLine("\nOdaberite opciju za upravljanje zaposlenicima:\n");
            Console.WriteLine("1. Dodaj zaposlenika");
            Console.WriteLine("2. Obriši zaposlenika");
            Console.WriteLine("3. Ažuriraj mjesečnu plaću zaposlenika");
            Console.WriteLine("4. Povratak");

            Console.WriteLine();

            int odabranaOpcija = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch (odabranaOpcija)
            {
                case 1:
                    DodajZaposlenika(zaposlenici);
                    break;
                case 2:
                    ObrisiZaposlenika(zaposlenici);
                    break;
                case 3:
                    AzurirajMjesecnuPlacuZaposlenika(zaposlenici);
                    break;
                case 4:
                    nastavakUpravljanja = false;
                    break;
                default:
                    Console.WriteLine("Pogrešan unos. Molimo pokušajte ponovno.");
                    break;
            }
        }
    }

    static void PrikaziUtakmice(string putanjaUtakmice)
    {
        string[] linije = File.ReadAllLines(putanjaUtakmice);

        foreach (string linija in linije)
        {
            Console.WriteLine(linija);
        }
    }

    static List<Ulaznica> UcitajUlazniceIzDatoteke(string putanjaUlaznice)
    {
        List<Ulaznica>ulaznice=new List<Ulaznica>();

        foreach(string linija in File.ReadAllLines(putanjaUlaznice))
        {
            string[]dijelovi=linija.Split(",");

            ulaznice.Add(new Ulaznica(Convert.ToInt32(dijelovi[0]), Convert.ToInt32(dijelovi[1])));
        }
        return ulaznice;
    }

    static void PrikaziPrihodOdUlaznica(List<Ulaznica> ulaznice)
    {
        Console.WriteLine("Unesite mjesec (1-12)");
        Console.WriteLine();
        int unosMjeseca = Convert.ToInt32(Console.ReadLine());

        Ulaznica ulaznicaZaMjesec = null;

        foreach (var ulaznica in ulaznice)
        {
            if (ulaznica.Mjesec == unosMjeseca)
            {
                ulaznicaZaMjesec = ulaznica;
                break;
            }
        }

        if (ulaznicaZaMjesec != null)
        {
            Console.WriteLine();
            Console.WriteLine($"Prihod za {unosMjeseca}. mjesec: {ulaznicaZaMjesec.PrihodOdUlaznica} eura");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Pogresan unos.");
        }
    }

    static List<Sponzor> UcitajSponzoreIzDatoteke(string putanjaSponzori)
    {
        var sponzori = new List<Sponzor>();

        foreach (var linija in File.ReadLines(putanjaSponzori))
        {
            var dijelovi = linija.Split(",");

            if (dijelovi.Length == 3 && int.TryParse(dijelovi[0], out int mjesec) && int.TryParse(dijelovi[2], out int prihod))
            {
                sponzori.Add(new Sponzor(mjesec, dijelovi[1], prihod));
            }
        }

        return sponzori;
    }

    static void PrikazPrihodaOdSponzora(List<Sponzor> sponzori)
    {
        Console.WriteLine("Unesite mjesec (1-12)");
        Console.WriteLine();
        int unosMjeseca = Convert.ToInt32(Console.ReadLine());

        List<Sponzor> sponzoriZaMjesec = new List<Sponzor>();
        foreach (var sponzor in sponzori)
        {
            if (sponzor.Mjesec == unosMjeseca)
            {
                sponzoriZaMjesec.Add(sponzor);
            }
        }

        if (sponzoriZaMjesec.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine($"Sponzori za {unosMjeseca}. mjesec:");
            foreach (var sponzor in sponzoriZaMjesec)
            {
                Console.WriteLine();
                Console.WriteLine($"{sponzor.ImeSponzora} - {sponzor.PrihodSponzora} eura");
            }
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Pogresan unos ili nema sponzora za odabrani mjesec.");
        }
    }

    static int PrikaziRashodZaposleniciZaMjesec(int unosMjeseca, List<Zaposlenik> zaposlenici)
    {
        int ukupanRashod = 0;

        foreach (var z in zaposlenici)
        {
            if (z.MjesecnaPlaca > 0)
            {
                ukupanRashod += z.MjesecnaPlaca;
            }
        }

        return ukupanRashod;
    }

    static int PrikaziRashodIgraciZaMjesec(int unosMjeseca, List<Igrac> igraci)
    {
        int ukupanRashod = 0;

        foreach (var i in igraci)
        {
            if (i.MjesecnaPlaca > 0)
            {
                ukupanRashod += i.MjesecnaPlaca;
            }
        }

        return ukupanRashod;
    }

    static int PrikaziPrihodOdSponzoraZaMjesec(int unosMjeseca, List<Sponzor> sponzori)
    {
        int ukupanPrihod = 0;

        foreach (var s in sponzori)
        {
            if (s.Mjesec == unosMjeseca)
            {
                ukupanPrihod += s.PrihodSponzora;
            }
        }

        return ukupanPrihod;
    }

    static int PrikaziPrihodOdUlaznicaZaMjesec(int unosMjeseca, List<Ulaznica> ulaznice)
    {
        foreach (var ulaznica in ulaznice)
        {
            if (ulaznica.Mjesec == unosMjeseca)
            {
                return ulaznica.PrihodOdUlaznica;
            }
        }

        return 0;
    }

    static void PrikazPrihodaRashodaZaMjesecDobitkaGubitka(List<Sponzor> nizSponzora, List<Ulaznica> nizUlaznica, List<Zaposlenik> nizZaposlenika, List<Igrac> nizIgraca)
    {
        Console.WriteLine("Unesite mjesec (1-12): ");
        Console.WriteLine();
        int unosMjesecaZaPrihodeRashode = Convert.ToInt32(Console.ReadLine());

        int prihodZaMjesec = PrikaziPrihodOdSponzoraZaMjesec(unosMjesecaZaPrihodeRashode, nizSponzora) +
                             PrikaziPrihodOdUlaznicaZaMjesec(unosMjesecaZaPrihodeRashode, nizUlaznica);

        int rashodZaMjesec = PrikaziRashodZaposleniciZaMjesec(unosMjesecaZaPrihodeRashode, nizZaposlenika) +
                             PrikaziRashodIgraciZaMjesec(unosMjesecaZaPrihodeRashode, nizIgraca);

        int dobitakIliGubitak = prihodZaMjesec - rashodZaMjesec;

        Console.WriteLine($"\nPrihod za {unosMjesecaZaPrihodeRashode}. mjesec: {prihodZaMjesec} eura");
        Console.WriteLine($"Rashod za {unosMjesecaZaPrihodeRashode}. mjesec: {rashodZaMjesec} eura");

        if (dobitakIliGubitak >= 0)
        {
            Console.WriteLine($"Dobitak za {unosMjesecaZaPrihodeRashode}. mjesec: {dobitakIliGubitak} eura");
        }
        else
        {
            Console.WriteLine($"Gubitak za {unosMjesecaZaPrihodeRashode}. mjesec: {Math.Abs(dobitakIliGubitak)} eura");
        }
    }

    static void PrikazProsjecnihPrihodaRashoda(List<Sponzor> nizSponzora, List<Ulaznica> nizUlaznica, List<Zaposlenik> nizZaposlenika, List<Igrac> nizIgraca)
    {
        Console.WriteLine("Unesite mjesec (1-12): ");
        Console.WriteLine();
        int unosMjesecaZaProsjek = Convert.ToInt32(Console.ReadLine());

        double prosjekPrihod = ProsjekPrihoda(nizSponzora, nizUlaznica, unosMjesecaZaProsjek);
        double prosjekRashod = ProsjekRashoda(nizZaposlenika, nizIgraca, unosMjesecaZaProsjek);

        Console.WriteLine($"\nProsječni prihod u {unosMjesecaZaProsjek}. mjesecu: {prosjekPrihod} eura");
        Console.WriteLine($"Prosječni rashod u {unosMjesecaZaProsjek}. mjesecu: {prosjekRashod} eura");
    }

    static double ProsjekPrihoda(List<Sponzor> sponzori, List<Ulaznica> ulaznice, int mjesec)
    {
        double prihodSponzora = 0;
        foreach (var sponzor in sponzori)
        {
            if (sponzor.Mjesec == mjesec)
            {
                prihodSponzora += sponzor.PrihodSponzora;
            }
        }

        double prihodUlaznica = 0;
        foreach (var ulaznica in ulaznice)
        {
            if (ulaznica.Mjesec == mjesec)
            {
                prihodUlaznica += ulaznica.PrihodOdUlaznica;
            }
        }

        return (prihodSponzora + prihodUlaznica) / 12.0;
    }

    static double ProsjekRashoda(List<Zaposlenik> zaposlenici, List<Igrac> igraci, int mjesec)
    {
        double rashodZaposlenika = 0;
        double rashodIgraca = 0;

        foreach (var zaposlenik in zaposlenici)
        {
            rashodZaposlenika += zaposlenik.MjesecnaPlaca;
        }

        foreach (var igrac in igraci)
        {
            rashodIgraca += igrac.MjesecnaPlaca;
        }

        return (rashodZaposlenika + rashodIgraca) / 12.0;
    }

    public class Igrac
    {
        public string Ime;
        public int MjesecnaPlaca;

        public Igrac(string imeIgraca, int mjesecnaPlacaIgraca)
        {
            this.Ime = imeIgraca;
            this.MjesecnaPlaca = mjesecnaPlacaIgraca;
        }

        public string ToString()
        {
            return String.Format("{0} {1} eura",Ime, MjesecnaPlaca);
        }
    }

    public class Zaposlenik
    {
        public string Ime;
        public int MjesecnaPlaca;

        public Zaposlenik(string imeZaposlenika, int mjesecnaPlaca)
        {
            this.Ime = imeZaposlenika;
            this.MjesecnaPlaca = mjesecnaPlaca;
        }

        public string ToString()
        {
            return String.Format("{0} {1} eura", Ime, MjesecnaPlaca);
        }
    }

    public class Ulaznica
    {
        public int Mjesec;
        public int PrihodOdUlaznica;

        public Ulaznica(int mjesec, int prihodOdUlaznica)
        { 
            this.Mjesec = mjesec;
            this.PrihodOdUlaznica = prihodOdUlaznica;
        }
    }

    public class Sponzor
    {
        public int Mjesec;
        public string ImeSponzora;
        public int PrihodSponzora;

        public Sponzor(int mjesec, string imesponzora, int prihodSponzora)
        {
            this.Mjesec = mjesec;
            this.ImeSponzora = imesponzora;
            this.PrihodSponzora = prihodSponzora;
        }
    }

    class AsciiArtPrinter
    {
        public static void PrintAsciiArt(string logoPutanja)
        {
            string asciiArt = File.ReadAllText(logoPutanja);
            Console.WriteLine(asciiArt);
        }
    }
}
