using Exceptions.Models;
using static Exceptions.Models.Exchange;

namespace Exceptions
{
    internal class Program
    {
        public static double Exchange(Enum currecy, double Azn)
        {
            if (Azn < 0)
            {
                throw new ArgumentOutOfRangeException("Deyer menfi ola bilmez");
            }
            if (currecy is not Currecy currency )
            {
                throw new ArgumentException("Deyer duzgun deyil");
            }
            double rate = currency switch
            {
                Currecy.Usd => 1.7,
                Currecy.Eur => 1.8,
                Currecy.Try => 0.09,
                _ => throw new ArgumentOutOfRangeException("Deyer duzgun deyil"),
            };
            return Azn / rate;

        }
        public static void Main()
        {
            double resultUsd = Exchange(Currecy.Usd, 2);   
            Console.WriteLine(resultUsd);                 

            double resultEur = Exchange(Currecy.Eur, 10); 
            Console.WriteLine(resultEur);            

            double resultTry = Exchange(Currecy.Try, 3);   
            Console.WriteLine(resultTry);                  
        }
    }
}
