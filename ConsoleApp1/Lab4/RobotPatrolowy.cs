using ConsoleApp1.lab3;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Lab4
{
    public class RobotPatrolowy : Robot
    {
        public RobotPatrolowy(string nazwa, int energiaPoczatkowa): base(nazwa, energiaPoczatkowa) { 
        } // constructor end 

        public override void WykonajAkcje()
        {
            if(SprobujWykonacAkcje(10))
            {
                Console.WriteLine($"{Nazwa}: Wykonano patrol.");
            } else
            {
                Console.WriteLine($"{Nazwa}: za mało energii na patrol.");
            }
        }
    }
}
