using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System
{
    public class User
    {
        private static int nextId = 0;
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public List<Account> Accounts { get; private set; } = new List<Account>();

        public User(string name, string email, string password, string userName)
        {
            Id = ++nextId;
            Name = name;
            Email = email;
            Password = password;
            UserName = userName;
        }

        public void DisplayUserDetails()
        {
            Console.WriteLine("User Details:");
            Console.WriteLine("-------------");
            Console.WriteLine($"User ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Username: {UserName}");
            Console.WriteLine();
            foreach (var account in Accounts)
            {
                account.DisplayAccountDetails();
                Console.WriteLine();
            }
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine();
        }

        public void UpdateUserDetails(string name, string password, string userName)
        {
            Name = name;
            Password = password;
            UserName = userName;
        }

    }
}