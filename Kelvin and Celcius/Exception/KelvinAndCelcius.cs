namespace Kelvin_and_Celcius.Exception
{
    public class Celcius
    {
        public double Deegre { get; set; }
        public Celcius(double deegre)
        {
            Deegre = deegre;
        }
        public static implicit operator Kelvin(Celcius c)
        {
            return new Kelvin(c.Deegre + 273);
        }

    }
    public class Kelvin
    {
        public double Deegre { get; set; }
        public Kelvin(double deegre)
        {
            Deegre = deegre;
        }
    }
}


        
