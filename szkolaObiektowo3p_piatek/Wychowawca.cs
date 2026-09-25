using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace szkolaObiektowo3p_piatek
{
    public class Wychowawca : Nauczyciel
    {
        public Wychowawca()
        {
        }

        public Wychowawca(string imie, string nazwisko, 
            int wiek, string przedmiot) 
            : base(imie, nazwisko, wiek, przedmiot)
        {
            //:base odwołanie do konstruktora klasy bazowej tu Nauczyciel
        }
        public void wypiszDaneOWychowawcy()
        {
            Console.WriteLine("imie: "+imie);
            Console.WriteLine("nazwisko: " + nazwisko);
            Console.WriteLine("nauczany przedmiot " + przedmiot);

              }

        public override string? ToString()
        {
            return imie+", "+nazwisko;
        }
    }
}
