using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Lab4
{
    internal class ZbiornikWody: IUzupelnialnyWoda
    {
       public int ZapasWody { get; private set; }
        public ZbiornikWody(int zapasPoczatkowy)
        {
            if(zapasPoczatkowy < 0)
            {
                throw new ArgumentOutOfRangeException("Zapas początkowy wody nie może być ujemny");
            }
            ZapasWody = zapasPoczatkowy;
        }
        public void UzupelnijWode(int litry)
        {
            if (litry < 1 || litry > 20)
            {
                throw new ArgumentOutOfRangeException("Uzupełnienie wody nie mieści się w przedziale od 1 do 20 l.");
            }
            else
            {
                ZapasWody += litry;
            }
        }
    }
}
