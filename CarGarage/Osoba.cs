using System;

namespace CarGarage
{
    internal class Osoba
    {
        private const int MaksymalnaLiczbaSamochodow = 3;
        private readonly string?[] numeryRejestracyjne = new string?[MaksymalnaLiczbaSamochodow];
        private readonly Samochod?[] samochody = new Samochod?[MaksymalnaLiczbaSamochodow];

        private string imie;
        private string nazwisko;
        private string adresZamieszkania;
        private int liczbaSamochodow;

        public Osoba()
        {
            imie = "nieznane";
            nazwisko = "nieznane";
            adresZamieszkania = "nieznany";
            liczbaSamochodow = 0;
        }

        public Osoba(string imie_, string nazwisko_, string adresZamieszkania_)
        {
            imie = imie_;
            nazwisko = nazwisko_;
            adresZamieszkania = adresZamieszkania_;
            liczbaSamochodow = 0;
        }

        public string Imie
        {
            get => imie;
            set => imie = value;
        }

        public string Nazwisko
        {
            get => nazwisko;
            set => nazwisko = value;
        }

        public string AdresZamieszkania
        {
            get => adresZamieszkania;
            set => adresZamieszkania = value;
        }

        public int LiczbaSamochodow => liczbaSamochodow;

        public void DodajSamochod(string numerRejestracyjny)
        {
            if (LiczbaSamochodow >= MaksymalnaLiczbaSamochodow)
            {
                Console.WriteLine("Osoba posiada już maksymalną liczbę samochodów.");
                return;
            }

            for (int i = 0; i < numeryRejestracyjne.Length; i++)
            {
                if (numeryRejestracyjne[i] is null)
                {
                    numeryRejestracyjne[i] = numerRejestracyjny;
                    liczbaSamochodow++;
                    return;
                }
            }
        }

        public void DodajSamochod(Samochod samochod)
        {
            if (LiczbaSamochodow >= MaksymalnaLiczbaSamochodow)
            {
                Console.WriteLine("Osoba posiada już maksymalną liczbę samochodów.");
                return;
            }

            for (int i = 0; i < samochody.Length; i++)
            {
                if (samochody[i] is null)
                {
                    samochody[i] = samochod;
                    liczbaSamochodow++;
                    return;
                }
            }
        }

        public void UsunSamochod(string numerRejestracyjny)
        {
            for (int i = 0; i < numeryRejestracyjne.Length; i++)
            {
                if (numeryRejestracyjne[i] == numerRejestracyjny)
                {
                    numeryRejestracyjne[i] = null;
                    liczbaSamochodow--;
                    return;
                }
            }

            for (int i = 0; i < samochody.Length; i++)
            {
                if (samochody[i]?.NumerRejestracyjny == numerRejestracyjny)
                {
                    samochody[i] = null;
                    liczbaSamochodow--;
                    return;
                }
            }

            Console.WriteLine($"Nie znaleziono samochodu o numerze {numerRejestracyjny}.");
        }

        public void UsunSamochod(Samochod samochod)
        {
            for (int i = 0; i < samochody.Length; i++)
            {
                if (samochody[i] == samochod)
                {
                    samochody[i] = null;
                    liczbaSamochodow--;
                    return;
                }
            }

            Console.WriteLine("Nie znaleziono podanego samochodu.");
        }

        public void WypiszInfo()
        {
            Console.WriteLine($"Imię: {imie}");
            Console.WriteLine($"Nazwisko: {nazwisko}");
            Console.WriteLine($"Adres zamieszkania: {adresZamieszkania}");
            Console.WriteLine("Posiadane samochody:");

            foreach (string? numerRejestracyjny in numeryRejestracyjne)
            {
                if (numerRejestracyjny is not null)
                {
                    Console.WriteLine($"Numer rejestracyjny: {numerRejestracyjny}");
                }
            }

            foreach (Samochod? samochod in samochody)
            {
                samochod?.WypiszInfo();
            }
        }
    }
}
