using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace szkolaObiektowo3p_piatek
{
    public class Nauczyciel:Osoba
    {
        protected string przedmiot;

        public Nauczyciel()
        {
        }

        public Nauczyciel(string imie, string nazwisko, 
            int wiek, string przedmiot) 
            : base(imie, nazwisko, wiek)
        {
            this.przedmiot = przedmiot;
        }

        public override string? ToString()
        {
            return base.ToString()+" przedmiot "+przedmiot;

        }
    }
}
