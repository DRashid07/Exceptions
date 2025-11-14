using Kelvin_and_Celcius.Exception;

namespace Kelvin_and_Celcius
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Celcius c = new Celcius(5);
            Kelvin k = c; 

            Console.WriteLine(k.Deegre);
        }
    }
}
