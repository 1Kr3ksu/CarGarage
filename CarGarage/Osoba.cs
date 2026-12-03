using System;
using System.Collections.Generic;

namespace CarGarage
{
    internal class Osoba
    {
        private const int MaksymalnaLiczbaSamochodow = 3;
        private readonly List<string> numeryRejestracyjne = new();
        private readonly List<Samochod> samochody = new();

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

            numeryRejestracyjne.Add(numerRejestracyjny);
            liczbaSamochodow++;
        }

        public void DodajSamochod(Samochod samochod)
        {
            if (LiczbaSamochodow >= MaksymalnaLiczbaSamochodow)
            {
                Console.WriteLine("Osoba posiada już maksymalną liczbę samochodów.");
                return;
            }

            samochody.Add(samochod);
            liczbaSamochodow++;
        }

        public void UsunSamochod(string numerRejestracyjny)
        {
            if (numeryRejestracyjne.Remove(numerRejestracyjny))
            {
                liczbaSamochodow--;
                return;
            }

            Samochod? samochod = samochody.Find(s => s.NumerRejestracyjny == numerRejestracyjny);
            if (samochod is not null)
            {
                samochody.Remove(samochod);
                liczbaSamochodow--;
                return;
            }

            Console.WriteLine($"Nie znaleziono samochodu o numerze {numerRejestracyjny}.");
        }

        public void WypiszInfo()
        {
            Console.WriteLine($"Imię: {imie}");
            Console.WriteLine($"Nazwisko: {nazwisko}");
            Console.WriteLine($"Adres zamieszkania: {adresZamieszkania}");
            Console.WriteLine("Posiadane samochody:");

            foreach (string numerRejestracyjny in numeryRejestracyjne)
            {
                Console.WriteLine($"Numer rejestracyjny: {numerRejestracyjny}");
            }

            foreach (Samochod samochod in samochody)
            {
                samochod.WypiszInfo();
            }
        }
    }
}
