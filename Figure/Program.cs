namespace Figure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Menu");
                Console.WriteLine("1.Square");
                Console.WriteLine("2.Rectangular");
                Console.WriteLine("0.Exit");
                string choice = Console.ReadLine();
                Console.WriteLine(choice);
                if (choice == 0.ToString())
                    break;
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("Enter side:");
                            double side = Convert.ToDouble(Console.ReadLine());
                            Models.Square square = new Models.Square(side);
                            Console.WriteLine($"Square area: {square.CalcArea()}");
                            break;
                        case "2":
                            Console.WriteLine("Enter length:");
                            double length = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Enter width:");
                            double width = Convert.ToDouble(Console.ReadLine());
                            Models.Rectengular rectengular = new Models.Rectengular(length, width);
                            Console.WriteLine($"Rectangular area: {rectengular.CalcArea()}");
                            break;
                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("xeta"+ ex.Message);
                }
            }
        }
    }
}
