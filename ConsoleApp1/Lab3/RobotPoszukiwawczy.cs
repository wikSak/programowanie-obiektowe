using ConsoleApp1.lab3;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Lab3
{
    internal class RobotPoszukiwawczy : Robot
    {
        public int ZasiegSkanera { get; private set; }
        public RobotPoszukiwawczy(string nazwa, int energiaPoczatkowa, int zasiegSkanera) : base(nazwa, energiaPoczatkowa)
        {
            if (zasiegSkanera < 0)
            {
                throw new ArgumentOutOfRangeException("Zasięg skanera musi być większy od zera.", nameof(zasiegSkanera));
            }
            ZasiegSkanera = zasiegSkanera;
        } //construcctor end
        public override void WykonajAkcje()
        {
            if (SprobujWykonacAkcje(15))
            {
                Console.WriteLine($"{Nazwa}: Wykonano akcję skanowania. Zasięg: {ZasiegSkanera} m");
            } else
            {
                Console.WriteLine($"{Nazwa}: za mało energii na wykonanie skanowania.");
            }
        } //end
        public override void WyswietlStan()
        {
            base.WyswietlStan();
            Console.WriteLine($"{Nazwa}: zasięg skanera to {ZasiegSkanera} m");
        }
    }
}
