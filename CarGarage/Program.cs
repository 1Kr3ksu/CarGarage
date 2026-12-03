using CarGarage;

Samochod s1 = new Samochod("Fiat", "126p", 2, 650, 6.0, "WI 12345");
Samochod s2 = new Samochod("Syrena", "105", 2, 800, 7.6, "WI 54321");

Console.WriteLine($"Spalanie na trasie 250 km: {s1.ObliczSpalanie(250)} l");
Console.WriteLine($"Koszt przejazdu: {s1.ObliczKosztPrzejazdu(6.50)} zł");

Garaz g1 = new Garaz();
g1.Adres = "ul. Garażowa 1";
g1.Pojemnosc = 1;

Garaz g2 = new Garaz("ul. Garażowa 2", 2);

g1.WprowadzSamochod(s1);
g1.WypiszInfo();
g1.WprowadzSamochod(s2);

g2.WprowadzSamochod(s2);
g2.WprowadzSamochod(s1);
g2.WypiszInfo();
g2.WyprowadzSamochod();
g2.WypiszInfo();
g2.WyprowadzSamochod();
g2.WyprowadzSamochod();
Osoba osoba = new Osoba("Jan", "Kowalski", "ul. Przykładowa 1");
osoba.DodajSamochod(s1);
osoba.DodajSamochod("WI 98765");
osoba.WypiszInfo();

osoba.UsunSamochod("WI 12345");
