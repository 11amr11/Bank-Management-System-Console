using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System
{
    public class Bank
    {
        public string BankName { get; set; }
        public string Address { get; set; }

        public Bank(string bankName, string address)
        {
            BankName = bankName;
            Address = address;
        }

        public void DisplayBankDetails()
        {
            Console.WriteLine($"Bank Name: {BankName}");
            Console.WriteLine($"Address: {Address}");
        }
    }
}