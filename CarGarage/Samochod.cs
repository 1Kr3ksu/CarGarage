using System;

namespace CarGarage
{
    internal class Samochod
    {
        private readonly string marka;
        private readonly string model;
        private readonly int liczbaDrzwi;
        private readonly int pojemnoscSilnika;
        private readonly double spalanie;

        private readonly string numerRejestracyjny;

        public Samochod(string marka_, string model_, int liczbaDrzwi_, int pojemnoscSilnika_, double spalanie_, string numerRejestracyjny_)
        {
            marka = marka_;
            model = model_;
            liczbaDrzwi = liczbaDrzwi_;
            pojemnoscSilnika = pojemnoscSilnika_;
            spalanie = spalanie_;
            numerRejestracyjny = numerRejestracyjny_;
        }

        public string NumerRejestracyjny => numerRejestracyjny;

        public void WypiszInfo()
        {
            Console.WriteLine($"Marka: {marka}");
            Console.WriteLine($"Model: {model}");
            Console.WriteLine($"Liczba drzwi: {liczbaDrzwi}");
            Console.WriteLine($"Pojemność silnika: {pojemnoscSilnika}");
            Console.WriteLine($"Spalanie: {spalanie}");
            Console.WriteLine($"Numer rejestracyjny: {numerRejestracyjny}");
        }
    }
}
