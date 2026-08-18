using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System
{
    public class AccountServices
    {
        List<User> users = new List<User>();
        private User? currentUser;
        public Bank? bank= new Bank("name", "address");

        public bool IsUserLoggedIn()
        {
            return currentUser != null;
        }

        public bool ValidateUsername(string userName)
        {
                return users.Any(u => u.UserName == userName);           
        }

        public bool ValidateEmail(string email)
        {
                return users.Any(u => u.Email == email);
        }

        public void CreateUser(string name, string email, string password, string userName)
        {
            if (users.Any(u => u.Email == email))
            {
                Console.WriteLine("Email already exists.");
                return;
            }

            if (users.Any(u => u.UserName == userName))
            {
                Console.WriteLine("Username already exists.");
                return;
            }

            User newUser = new User(name, email, password, userName);
            users.Add(newUser);
            Console.WriteLine("User created successfully.");
        }

        public void UpdateUser(string password, string newName, string newPassword, string newUserName)
        {
            if (currentUser != null)
            {
                newName = string.IsNullOrWhiteSpace(newName) ? currentUser!.Name : newName;
                newUserName = string.IsNullOrWhiteSpace(newUserName) ? currentUser!.UserName : newUserName;
                newPassword = string.IsNullOrWhiteSpace(newPassword) ? currentUser!.Password : newPassword;


                currentUser.UpdateUserDetails(newName, newPassword, newUserName);

                Console.WriteLine("User details updated successfully.");
            }
        }

        public bool ValidatePassword(string password)
        {
                return currentUser != null && currentUser.Password == password;
        }

        public void ShowUserDetails()
        {
            if (currentUser != null)
            {
                currentUser.DisplayUserDetails();
            }
            else
            {
                Console.WriteLine("You are not logged in.");
                return;
            }
        }

        public void DeleteUser(string Password)
        {
            string userName;
            if (currentUser != null)
            {
                userName = currentUser!.UserName;
                currentUser.Accounts.Clear();
                users.Remove(currentUser);
                Logout();
                Console.WriteLine($"User with Username: {userName} deleted successfully.");
            }
            else
            {
                Console.WriteLine("User not found.");
                return;
            }
        }

        public void Login(string email, string password)
        {

            currentUser = users.FirstOrDefault(u => u.Email == email && u.Password == password)!;
            if (currentUser != null)
            {
                Console.WriteLine("Login successful.");
                Console.WriteLine();
                currentUser.DisplayUserDetails();
            }
            else
            {
                Console.WriteLine("Invalid email or password.");
                return;
            }
        }

        public void Logout()
        {
            if (currentUser != null)
            {
                Console.WriteLine($"User {currentUser.Name} logged out successfully.");
                currentUser = null;
            }
            else
            {
                Console.WriteLine("No user is currently logged in.");
                return;
            }
        }

        public bool ValidateAccountNumber(string accountNumber)
        {
            return users.Any(u => u.Accounts.Any(a => a.AccountNumber == accountNumber));
        }
        public void CreateAccount(string accountNumber, decimal balance, string accountType, Bank bank)
        {

            if (currentUser != null)
            {
                if (currentUser.Accounts.Any(a => a.AccountNumber == accountNumber))
                {
                    Console.WriteLine("Account number already exists for this user.");
                    return;
                }
                Account newAccount = new Account(accountNumber, currentUser.Name, balance, accountType, bank);
                currentUser.Accounts.Add(newAccount);
                Console.WriteLine("Account created successfully.");
            }
            else
            {
                Console.WriteLine("No user is currently logged in.");
                return;
            }
        }

        public void DeleteAccount(string accountNumber)
        {
            if (currentUser != null)
            {
                Account account = currentUser.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber)!;
                if (account != null)
                {
                    currentUser.Accounts.Remove(account);
                    Console.WriteLine($"Account {accountNumber} deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Account not found.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("You are not currently logged in.");
                return;
            }
        }
        public void ShowAccountDetails(string accountNumber)
        {
            if (currentUser != null)
            {
                Account account = currentUser.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber)!;
                if (account != null)
                {
                    account.DisplayAccountDetails();
                }
                else
                {
                    Console.WriteLine("Account not found.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("You are not currently logged in.");
                return;
            }
        }

        public void Deposit(string accountNumber, decimal amount)
        {
            if (currentUser != null)
            {
                Account account = currentUser.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber)!;
                if (account != null)
                {
                    account.Balance += amount;
                    Console.WriteLine($"Deposited {amount:C} to account {accountNumber}. New balance: {account.Balance:C}");
                }
                else
                {
                    Console.WriteLine("Account not found.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("You are not currently logged in.");
                return;
            }
        }

        public void Withdraw(string accountNumber, decimal amount)
        {
            if (currentUser != null)
            {
                Account account = currentUser.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber)!;
                if (account != null)
                {
                    if (account.Balance >= amount)
                    {
                        account.Balance -= amount;
                        Console.WriteLine($"Withdrew {amount:C} from account {accountNumber}. New balance: {account.Balance:C}");
                    }
                    else
                    {
                        Console.WriteLine("Insufficient balance.");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("Account not found.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("You are not currently logged in.");
                return;
            }
        }

        public void ShowAllUsers()
        {
            if (users.Count == 0)
            {
                Console.WriteLine("No users found.");
                return;
            }
            Console.WriteLine("All Users:");
            foreach (var user in users)
            {
                user.DisplayUserDetails();
                Console.WriteLine();
            }
        }
    }
}