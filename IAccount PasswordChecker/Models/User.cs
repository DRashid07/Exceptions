using System;
using System.Linq;
namespace IAccount_PasswordChecker.Models
{
    public class User: IAccount
    {
        private static int _counter=0;
        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                if (!PasswordChecker(value))
                    throw new Exception("Şifre teleblere cavab vermir!");

                _password = value;
            }
        }
        public User(string fullname, string email, string password)
        {
            
            Fullname = fullname;
            Email = email;
            Password = password;
        }
        public bool PasswordChecker (string password)
        {
            if (password.Length < 8)
            {
                return false;
            }
            if (!password.Any(char.IsUpper))
            {
                return false;
            }
            if (!password.Any(char.IsLower))
            {
                return false;
            }
            if (!password.Any(char.IsDigit))
            {
                return false;
            }
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                return false;
            }
            Console.WriteLine("Password is strong.");
            return true;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Full Name: {Fullname}");
            Console.WriteLine($"Email: {Email}");
        }
    }
}
