using System;
using IAccount_PasswordChecker.Models;

namespace IAccount_PasswordChecker
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Fullname: ");
                string fullname = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                User user = new(fullname, email, password);

                Console.WriteLine("\nUser yaradıldı:");
                user.ShowInfo();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xəta: " + ex.Message);
            }

            Console.WriteLine("\nProqram bitdi. Çıxmaq üçün Enter bas.");
            Console.ReadLine();
        }
    }
}

