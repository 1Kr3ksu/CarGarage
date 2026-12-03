using System;

namespace CarGarage
{
    internal class Samochod
    {
        private string marka;
        private string model;
        private int liczbaDrzwi;
        private int pojemnoscSilnika;
        private double srednieSpalanie;
        private string numerRejestracyjny;
        private double ostatnieZuzyciePaliwa;

        public Samochod()
        {
            marka = "nieznana";
            model = "nieznany";
            liczbaDrzwi = 0;
            pojemnoscSilnika = 0;
            srednieSpalanie = 0;
            numerRejestracyjny = "brak";
            ostatnieZuzyciePaliwa = 0;
        }

        public Samochod(string numerRejestracyjny_)
            : this()
        {
            numerRejestracyjny = numerRejestracyjny_;
        }

        public Samochod(string marka_, string model_, int liczbaDrzwi_, int pojemnoscSilnika_, double spalanie_, string numerRejestracyjny_)
        {
            marka = marka_;
            model = model_;
            liczbaDrzwi = liczbaDrzwi_;
            pojemnoscSilnika = pojemnoscSilnika_;
            srednieSpalanie = spalanie_;
            numerRejestracyjny = numerRejestracyjny_;
            ostatnieZuzyciePaliwa = 0;
        }

        public string NumerRejestracyjny => numerRejestracyjny;

        public double ObliczSpalanie(double dlugoscTrasy)
        {
            ostatnieZuzyciePaliwa = dlugoscTrasy * srednieSpalanie / 100;
            return ostatnieZuzyciePaliwa;
        }

        public double ObliczKosztPrzejazdu(double cenaPaliwa)
        {
            return ostatnieZuzyciePaliwa * cenaPaliwa;
        }

        public double ObliczKosztPrzejazdu(double dlugoscTrasy, double cenaPaliwa)
        {
            return ObliczSpalanie(dlugoscTrasy) * cenaPaliwa;
        }

        public void WypiszInfo()
        {
            Console.WriteLine($"Marka: {marka}");
            Console.WriteLine($"Model: {model}");
            Console.WriteLine($"Liczba drzwi: {liczbaDrzwi}");
            Console.WriteLine($"Pojemność silnika: {pojemnoscSilnika}");
            Console.WriteLine($"Średnie spalanie: {srednieSpalanie}");
            Console.WriteLine($"Numer rejestracyjny: {numerRejestracyjny}");
        }

        public void WypiszIloscSamochodow()
        {
            Console.WriteLine($"Samochód o numerze rejestracyjnym {numerRejestracyjny}");
        }
    }
}
