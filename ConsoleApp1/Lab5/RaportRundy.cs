using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Lab5
{
    public class RaportRundy
    {
        // Numer kolejnej zapisanej rundy
        public int NumerRundy { get; set; }
        // Liczba robotów, które wykonały akcję 
        public int UdaneAkacje { get; set; }
        //Liczba robotów, które podjęły próbę bez powodzenia
        public int NieudaneProby { get; set; }
        //Suma jednostek energii zużytych przez roboty w danej rundzie
        public int ZuzytaEnergia { get; set; }

    }
}
