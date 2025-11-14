namespace Figure.Models
{
    public class Rectengular: Figure
    {
        private double _length;
        private double _width;
        public double Length
        {
            get => _length;
            set
            {
                if (value <= 0)
                    throw new Exception("Length mənfi və ya 0 ola bilməz!");
                _length = value;
            }
        }
        public double Width
        {
            get => _width;
            set
            {
                if (value <= 0)
                    throw new Exception("Width mənfi və ya 0 ola bilməz!");
                _width = value;
            }
        }
        public Rectengular(double length, double width)
        {
            Length = length;
            Width = width;
        }
        public override double CalcArea()
        {
            return Length * Width;
        }

    }
}
