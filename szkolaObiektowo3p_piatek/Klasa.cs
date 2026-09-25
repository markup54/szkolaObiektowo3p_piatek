using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace szkolaObiektowo3p_piatek
{
    public class Klasa
    {
        private string nazwaKlasy;
        private int poziom;
        private char zawod;
        private List<Uczen> uczniowie;
        private Wychowawca wychowawca;

        public Klasa(int poziom, char zawod, Wychowawca wychowawca)
        {
            this.poziom = poziom;
            this.zawod = zawod;
            this.wychowawca = wychowawca;
            uczniowie = new List<Uczen>();
            nazwaKlasy = poziom.ToString() + zawod;
        }
        public void dodajUczniaDoKlasy(Uczen uczen)
        {
            if (uczniowie.Contains(uczen))
            {
                return;
            }
            uczniowie.Add(uczen);
        }
        public void usunUczniaZKlasy(Uczen uczen)
        {
            if (uczniowie.Contains(uczen))
            {
                uczniowie.Remove(uczen);
            }
        }
        public void wypiszInfoOKlasie()
        {
            Console.WriteLine("Klasa: "+nazwaKlasy);
            Console.WriteLine("Wychowawca: " + wychowawca.ToString());
            foreach (Uczen uczen in uczniowie)
            {
                Console.WriteLine(uczen.ToString());
            }
        }
    }
}
