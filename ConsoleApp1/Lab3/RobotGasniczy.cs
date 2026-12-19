using System;
using System.Collections.Generic;
using System.Text;


namespace ConsoleApp1.lab3
{
    internal class RobotGasniczy : Robot
    {
        public int ZapasWody { get; private set; }

        public RobotGasniczy(string nazwa, int energiaPoczatkowa, int zapasWody) : base(nazwa, energiaPoczatkowa)
        {
            if (zapasWody < 0)
            {
                throw new ArgumentOutOfRangeException(
                    "Zapas wody nie może być ujemny", nameof(zapasWody));
            }
            ZapasWody = zapasWody;
        } // constructor end

        public override void WykonajAkcje()
        {
            if (ZapasWody < 10)
            {
                throw new ArgumentException($"{Nazwa}: Za mało wody.");
            }

            if (SprobujWykonacAkcje(20))
            {
                Console.WriteLine($"{Nazwa}: wykonano akcję gaśniczą.");
                ZapasWody -= 10;
            }
            else
            {
                Console.WriteLine($"{Nazwa}: za mało energii na akcję gaśniczą.");
            }
        }

        public override void WyswietlStan()
        {
            base.WyswietlStan();
            Console.WriteLine($"Stan wody {Nazwa}: {ZapasWody}");
        }

    }
}
