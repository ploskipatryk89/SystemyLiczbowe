using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemyLiczbowe.Model
{
    public static class SystemLiczbowy
    {
        public static string KonwertujZDziesietnego(long liczba, int system)
        {
            if (system != 2 && system != 8 && system != 10 && system != 16)
            {
                throw new ArgumentException("Nieprawidlowy system liczbowy. Wybierz 2, 8, 10 lub 16");
            }

            return Convert.ToString(liczba, system).ToUpper();
        }

        public static long KonwertujNaDziesietny(string liczba, int system)
        {
            if (system != 2 && system != 8 && system != 10 && system != 16)
                throw new ArgumentException("Nieprawidłowy system liczbowy. Wybierz 2, 8, 10 lub 16.");

            return Convert.ToInt64(liczba, system);
        }

    }


}
