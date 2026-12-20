using ConsoleApp1.lab3;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Lab5
{
    internal class CentrumSterowania
    {
        public List<Robot> Lista { get; private set; }
        public CentrumSterowania(List<Robot> lista) { 
            Lista = lista;
                      
        } //constructor end
        public RaportRundy WykonajRunde(int numerRundy)
        {
            int udane = 0;
            int nieudane = 0;
            int zuzytaEnergia = 0;
            foreach (var robot in Lista)
            {
                int akcje = robot.LiczbaAkcji;
                int energia = robot.Energia;
                try
                {
                    robot.WykonajAkcje();
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }


                if (robot.LiczbaAkcji > akcje)
                {
                    udane++;
                    zuzytaEnergia = energia - robot.Energia;
                } else
                {
                    nieudane++;
                }
            }


            return new RaportRundy
            {
                NumerRundy = numerRundy,
                UdaneAkacje = udane,
                NieudaneProby = nieudane,
                ZuzytaEnergia = zuzytaEnergia
            };
        }
    }
}
