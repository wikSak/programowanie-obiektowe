
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;


namespace ConsoleApp1.lab3
{
    public abstract class Robot
    {
        public string Nazwa { get; }
        public int Energia { get; private set; }
        public int LiczbaAkcji { get; private set; }

        protected Robot(string nazwa, int energiaPoczatkowa)
        {

            if (string.IsNullOrWhiteSpace(nazwa))
            {
                throw new ArgumentException(
                    "Nazwa nie może być pusta", nameof(nazwa));
            }

            string poprawnaNazwa = nazwa.Trim();

            if (poprawnaNazwa.Length < 2)
            {
                throw new ArgumentException(
                    "Nazwa musi mieć co najmniej 2 znaki",
                    nameof(nazwa));
            }

            if (energiaPoczatkowa < 0 || energiaPoczatkowa > 100)
            {
                throw new ArgumentOutOfRangeException(
                    "Energia początkowa musi należeć do zakresu 0-100",
                    nameof(energiaPoczatkowa));
            }

            Nazwa = poprawnaNazwa;
            Energia = energiaPoczatkowa;
            LiczbaAkcji = 0;

        } //koniec kkonstruktora

        public void Doladuj(int jednostki)
        {
            if (jednostki < 1 || jednostki > 100)
            {
                throw new ArgumentOutOfRangeException(
                    "Doładowanie musi należeć do zakresu 1-100");
            }
            //sprawdza, które jest mniejsze i przypisuje taką wartość
            Energia = Math.Min(100, Energia + jednostki);
        }// end

        public virtual void WyswietlStan()
        {
            Console.WriteLine($"{Nazwa} \tEnergia: {Energia}    akcje: {LiczbaAkcji}");
        }

        protected bool SprobujWykonacAkcje(int koszt)
        {
            if (koszt <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(koszt), "Koszt akcji musi być większy od zera!");
            }
            if (Energia < koszt)
            {
                return false;
            }

            Energia -= koszt;
            LiczbaAkcji++;
            return true;
        } //end
        public abstract void WykonajAkcje();
        //public virtual void WykonajAkcje()
        //{
            
        //    if (SprobujWykonacAkcje(10))
        //    {
        //        Console.WriteLine($"{Nazwa}: wykonano kontrolę terenu.");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"{Nazwa}: za mało energii na kontrolę terenu.");
        //    }
        //}

    }
}
