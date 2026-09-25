// See https://aka.ms/new-console-template for more information
using szkolaObiektowo3p_piatek;

Console.WriteLine("Hello, World!");


//klasa Osoba 
//w JAvie każda klasa w oddzielnym pliku tu może być w jednym
//testowanie klasy osoba
//modyfikatory dostępu
//pola metody konstruktor

Osoba osoba = new Osoba();//wywołanie konstruktora
//nowy obiekt klasy Osoba
/*
 * niedostępne dla pól prywatnych 
 * można tylko na publicznych
 * osoba.imie = "Jaś";
osoba.nazwisko = "Muchomorek";
osoba.wiek = 12;
Console.WriteLine("imię: "+osoba.imie);*/
Console.WriteLine(osoba);

Osoba osoba2 = new Osoba("Ala","Jarzębinka",10);//wywołanie konstruktora
Console.WriteLine(osoba2);
//Console.WriteLine(osoba2.imie);

Uczen uczen = new Uczen();
Console.WriteLine("Liczba uczniów "+Uczen.LiczbaUczniow);
Uczen uczen1 = new Uczen("Kasia","Masia",13);
Console.WriteLine("Liczba uczniów " + Uczen.LiczbaUczniow);
Console.WriteLine("info o obiekcie uczen");
Console.WriteLine(uczen);
Console.WriteLine("info o obiekcie uczen1");
Console.WriteLine(uczen1);

Uczen uczen2 = new Uczen();
Console.WriteLine("Liczba uczniów " + Uczen.LiczbaUczniow);
//Wywołanie pola klasy poprawne Uczen.LiczbaUczniow
//nazwa klasy . nazwa pola

Nauczyciel nauczycielWF = new Nauczyciel("Asia", "Pomidor", 30, "Wf");
Console.WriteLine(nauczycielWF);

Wychowawca wychowawca3pte = new Wychowawca("Angelika", "Rybka", 25, "fizyka");
wychowawca3pte.wypiszDaneOWychowawcy();

Klasa klasa3p = new Klasa(3,'p',wychowawca3pte);
klasa3p.wypiszInfoOKlasie();
klasa3p.dodajUczniaDoKlasy(uczen);
klasa3p.dodajUczniaDoKlasy(uczen1);
klasa3p.dodajUczniaDoKlasy(uczen2);
klasa3p.wypiszInfoOKlasie();
