using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System
{
    public class Account
    {
        private static int nextId = 0;
        public int Id { get; private set; }
        public string AccountNumber { get; private set; }
        public string AccountHolderName { get; private set; }
        public decimal Balance { get; set; }
        public string AccountType { get; private set; }        
        
        public Bank Bank { get; private set; }

        public Account(string accountNumber, string accountHolderName, decimal balance, string accountType, Bank bank)
        {
            Id = ++nextId;
            AccountNumber = accountNumber;
            AccountHolderName = accountHolderName;
            Balance = balance;
            AccountType = accountType;
            Bank = bank;
        }

        public void DisplayAccountDetails()
        {
            Bank.DisplayBankDetails();
            Console.WriteLine();
            Console.WriteLine("Account Details:");
            Console.WriteLine("----------------");
            Console.WriteLine($"Account ID: {Id}");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Account Holder Name: {AccountHolderName}");
            Console.WriteLine($"Balance: {Balance:C}");
            Console.WriteLine($"Account Type: {AccountType}");
        }
    }
}