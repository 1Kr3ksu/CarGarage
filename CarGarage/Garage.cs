namespace CarGarage
{
    internal class Garaz
    {
        private string adres;
        private int pojemnosc;
        private int liczbaSamochodow;
        private Samochod[]? samochody;

        public Garaz()
        {
            adres = "nieznany";
            pojemnosc = 0;
            liczbaSamochodow = 0;
            samochody = null;
        }

        public Garaz(string adres_, int pojemnosc_)
        {
            adres = adres_;
            pojemnosc = pojemnosc_;
            samochody = new Samochod[pojemnosc];
        }

        public string Adres
        {
            get => adres;
            set => adres = value;
        }

        public int Pojemnosc
        {
            get => pojemnosc;
            set
            {
                pojemnosc = value;
                samochody = value > 0 ? new Samochod[value] : null;
                liczbaSamochodow = 0;
            }
        }

        public int LiczbaSamochodow => liczbaSamochodow;

        public void WprowadzSamochod(Samochod samochod)
        {
            if (liczbaSamochodow == pojemnosc)
            {
                Console.WriteLine("Garaż jest pełny.");
                return;
            }

            samochody![liczbaSamochodow] = samochod;
            liczbaSamochodow++;
        }

        public Samochod WyprowadzSamochod()
        {
            if (liczbaSamochodow == 0)
            {
                Console.WriteLine("Garaż jest pusty.");
                return null!;
            }

            liczbaSamochodow--;
            Samochod samochod = samochody![liczbaSamochodow];
            samochody[liczbaSamochodow] = null!;
            return samochod;
        }

        public void WypiszInfo()
        {
            Console.WriteLine($"Adres garażu: {adres}");
            Console.WriteLine($"Pojemność garażu: {pojemnosc}");
            Console.WriteLine($"Liczba samochodów: {liczbaSamochodow}");

            for (int i = 0; i < liczbaSamochodow; i++)
            {
                samochody![i].WypiszInfo();
            }
        }
    }
}
