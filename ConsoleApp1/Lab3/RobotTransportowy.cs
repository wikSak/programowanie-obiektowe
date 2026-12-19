using ConsoleApp1.lab3;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Lab3
{
    internal class RobotTransportowy: Robot
    {
        public int Ladownosc {  get; private set; }
        public RobotTransportowy(string nazwa, int energiaPoczatkowa, int ladownosc) : base(nazwa, energiaPoczatkowa) { 
            if(ladownosc <= 0)
            {
                throw new ArgumentOutOfRangeException($"{Nazwa}: Ładowność musi być większa od 0.");
            }
            Ladownosc = ladownosc;
        }//constructor end

        public override void WykonajAkcje()
        {
            if (SprobujWykonacAkcje(25))
            {
                Console.WriteLine($"{Nazwa}: Wykonano akcję przewiezienia ładunku.");
            }
            else { 
                Console.WriteLine($"{Nazwa}: Za mało energii do przewiezienia ładunku.");
            }
        }
    }
}
