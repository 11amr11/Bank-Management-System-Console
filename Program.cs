using Bank_Management_System;

Bank bank1 = new Bank("Banque du Caire", "123 Main St, Cairo, Egypt");
Bank bank2 = new Bank("Banque Misr", "456 Elm St, Cairo, Egypt");
Bank bank3 = new Bank("CIB", "789 Oak St, Cairo, Egypt");

AccountServices accountServices = new AccountServices();

while (true)
{
    Console.Clear();

    if (!accountServices.IsUserLoggedIn())
    {
        UserMenu();
        int.TryParse(Console.ReadLine(), out int firstChoice);

        switch (firstChoice)
        {
            case 1:
                CreateNewUser();
                break;
            case 2:
                Login();
                break;
            case 3:
                ShowAllUsers();
                break;
            case 4:
                Console.WriteLine("Exiting the program... \nGoodbye!");
                return;
        }

        continue;
    }

    MainMenu();
    int.TryParse(Console.ReadLine(), out int menuChoice);

        switch (menuChoice)
        {
            case 1:
                CreateNewAccount();
                break;
            case 2:
                DeleteAccount();
                break;
            case 3:
                ShowAccountDetails();
                break;
            case 4:
                Deposit();
                break;
            case 5:
                Withdraw();
                break;
            case 6:
                ShowUserDetails();
                break;
            case 7:
                UpdateUser();
                break;
            case 8:
                DeleteUser();
                break;
            case 9:
                Logout();
                break;
            case 10:
                return;
        }


    void CreateNewAccount()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        ChooseBank();
        int.TryParse(Console.ReadLine(), out int bankChoice);

        switch(bankChoice)
        {
            case 1:
                accountServices.bank = bank1;
                break;
            case 2:
                accountServices.bank = bank2;
                break;
            case 3:
                accountServices.bank = bank3;
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
        if (bankChoice > 0 && bankChoice < 4)
        {
            Console.WriteLine();
            Console.WriteLine("Enter Account details: ");
            Console.WriteLine();

            Console.Write("Account number: ");
            string accountNumber = Console.ReadLine()!;

            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                Console.WriteLine("Please enter a vaild number");
                return;
            }

            if (accountServices.ValidateAccountNumber(accountNumber))
            {
                Console.WriteLine("Account number already exists! Please try again.");
                Console.WriteLine("Press any key...");
                Console.ReadKey();
                return;
            }

            decimal balance = 0;

            Console.Write("Account type: ");
            Console.WriteLine("1. Checking");
            Console.WriteLine("2. Saving");

            string accountType;
            string checking = "Checking";
            string saving = "Saving";

            int.TryParse(Console.ReadLine(), out int typeChoice);

            switch (typeChoice)
            {
                case 1:
                    accountType = checking;
                    break;
                case 2:
                    accountType = saving;
                    break;
                default:
                    Console.WriteLine("invalid choice!");
                    Console.ReadKey();
                    return;

            }

            accountServices.CreateAccount(accountNumber, balance, accountType, accountServices.bank!);
            
            Console.WriteLine();
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid choice. Please try again.");
            Console.WriteLine("Press any key...");
            Console.ReadKey();
            return;
        }
    }

    void DeleteAccount()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        Console.Write("Enter account number to delete: ");
        string accountNumber = Console.ReadLine()!;
        
        accountServices.DeleteAccount(accountNumber);
        
        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }

    void ShowAccountDetails()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        Console.Write("Enter account number to view details: ");
        string accountNumber = Console.ReadLine()!;

        accountServices.ShowAccountDetails(accountNumber);
        
        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }


    void ShowAllUsers()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        accountServices.ShowAllUsers();
        
        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }


    void CreateNewUser()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();
        Console.WriteLine("Enter user details:");
        Console.WriteLine();

        Console.Write("Username: ");
        string userName = Console.ReadLine()!;

        if (accountServices.ValidateUsername(userName))
        {
            Console.WriteLine("Username already exists!");
            Console.ReadKey();
            return;
        }

        Console.Write("Name: ");
        string name = Console.ReadLine()!;

        Console.Write("Email: ");
        string email = Console.ReadLine()!;

        if (accountServices.ValidateEmail(email))
        {
            Console.WriteLine("Email already exists!");
            Console.ReadKey();
            return;
        }

        Console.Write("Password: ");
        string password = Console.ReadLine()!;

        accountServices.CreateUser(name, email, password, userName);

        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }

    void DeleteUser()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        Console.Write("Enter your Password to Delete this User: ");
        string password = Console.ReadLine()!;

        if (!accountServices.ValidatePassword(password))
        {
            Console.WriteLine("Wrong password! Try again.");
            Console.ReadKey();
            return;
        }

        accountServices.DeleteUser(password);

        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }


    void UpdateUser()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();
        Console.WriteLine("NOTE: IF YOU WANT TO CHANGE A SPECIFIC FIELD PRESS ENTER FOR THE OTHER FIELDS!");
        Console.WriteLine();

        Console.WriteLine("Enter your password:");
        string password = Console.ReadLine()!;

        if (!accountServices.ValidatePassword(password))
        {
            Console.WriteLine("Wrong password! Try again.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine();

        Console.WriteLine("Enter your new details:");
        Console.Write("New Name: ");
        string newName = Console.ReadLine()!;

        Console.Write("New Password: ");
        string newPassword = Console.ReadLine()!;

        Console.Write("New Username: ");
        string newUserName = Console.ReadLine()!;

        accountServices.UpdateUser(password, newName, newPassword, newUserName);

        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }

    void ShowUserDetails()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        accountServices.ShowUserDetails();

        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }

    void Login()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();
        Console.WriteLine("Enter login details:");
        Console.WriteLine();

        Console.Write("Email: ");
        string email = Console.ReadLine()!;

        Console.Write("Password: ");
        string password = Console.ReadLine()!;

        accountServices.Login(email, password);
        
        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }

    void Logout()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        accountServices.Logout();

        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }

    void Deposit()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        string accountNumber = null!;

        if (accountServices.ValidateAccountNumber(accountNumber))
        {
            Console.WriteLine("Please Create a Bank Account first!");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter your Bank Account Number to Deposit: ");
        accountNumber = Console.ReadLine()!;

        Console.WriteLine("Enter the amount to deposit: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Invalid amount!");
            Console.ReadKey();
            return;
        }

        accountServices.Deposit(accountNumber, amount);

        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }
    
    void Withdraw()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();

        string accountNumber = null!;

        if (accountServices.ValidateAccountNumber(accountNumber))
        {
            Console.WriteLine("Please Create a Bank Account first!");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter your Bank Account Number to Withdraw: ");
        accountNumber = Console.ReadLine()!;

        Console.WriteLine("Enter the amount to withdraw: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Invalid amount!");
            Console.ReadKey();
            return;
        }

        accountServices.Withdraw(accountNumber, amount);
        
        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }

    void ChooseBank()
    {
        Console.WriteLine("Choose your Bank: ");
        Console.WriteLine();
        Console.WriteLine("1. Banque du Caire");
        Console.WriteLine("2. Banque Misr");
        Console.WriteLine("3. CIB");
        Console.WriteLine();
        Console.Write("Enter your choice: ");
    }

    void MainMenu()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();
        Console.WriteLine("[1] Create new Bank Account.");
        Console.WriteLine("[2] Delete Bank Account.");
        Console.WriteLine("[3] Show Bank Account Details.");
        Console.WriteLine("[4] Deposit.");
        Console.WriteLine("[5] Withdraw.");
        Console.WriteLine("[6] Show User Details.");
        Console.WriteLine("[7] Update User Details.");
        Console.WriteLine("[8] Delete this User.");
        Console.WriteLine("[9] Logout.");
        Console.WriteLine("[10] Exit.");
        Console.WriteLine();
        Console.WriteLine("============================================");
        Console.Write("What do you wanna do? Enter your choice between [1 to 10]: ");
    }

    void UserMenu()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("|          Bank Management System          |");
        Console.WriteLine("============================================");
        Console.WriteLine();
        Console.WriteLine("[1] Signup.");
        Console.WriteLine("[2] Login.");
        Console.WriteLine("[3] Show All Users.");
        Console.WriteLine("[4] Exit.");
        Console.WriteLine("============================================");
        Console.Write("What do you wanna do? Enter your choice between [1 to 4]: ");
    }
}