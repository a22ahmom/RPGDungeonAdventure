using System;
using System.Collections.Generic;
using System.Text;
using ConsoleTables;

namespace RPGDungeonAdventure
{
    internal class Account
    {
        private string readUsername = "";
        private string readPIN = "";
        private string readPINAgain = "";
        private UserManager userManager = new UserManager();
        private bool loop = true;
        private bool accountCreation = true;
        private bool isLoggedIn = true;
        private int numOfUsers = 0;
        private List<Transaction> listOfTransactions = new List<Transaction>();

        public void InitializeProgram()
        {
            Console.WriteLine("================================");
            Console.WriteLine("        C# Banking System       ");
            Console.WriteLine("================================");
            Console.WriteLine();

            Console.WriteLine("Welcome to C# Bank");
            Console.WriteLine();           

            while (loop)
            {
                MenuOptions();
            }            
        }

        private void MenuOptions()
        {
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.WriteLine();

            Console.Write("Choose an option: ");
            string menuOptionSelected = Console.ReadLine();
            Console.WriteLine();

            switch (menuOptionSelected)
            {
                case "1":
                    while (accountCreation)
                    {
                        CreateAccount();                        
                    }
                    accountCreation = true;
                    break;
                case "2":
                    LoginIntoAccount();
                    isLoggedIn = true;
                    break;
                case "3":
                    Console.WriteLine("You've successfully exited the program. See you again soon!");
                    loop = false;
                    break;
                default:
                    Console.WriteLine("Couldn't select an option!");
                    break;
            }
        }

        private void CreateAccount()
        {
            Console.Write("Enter username: ");
            readUsername = Console.ReadLine();

            Console.Write("Enter PIN: ");
            readPIN = Console.ReadLine();

            Console.Write("Re-type PIN: ");
            readPINAgain = Console.ReadLine();
            Console.WriteLine();

            if (readPIN == readPINAgain)
            {
                User user = new User(readUsername, readPIN);                               

                userManager.AddUser(user);

                numOfUsers++;

                Console.WriteLine("Account has been successfully created!");
                Console.WriteLine();

                accountCreation = false;
            }
            else
            {
                Console.WriteLine("PINs do not match. Try again!");
                Console.WriteLine();
            }           
        }

        private void LoginIntoAccount()
        {
            Console.Write("Enter username: ");
            string read_username = Console.ReadLine();

            Console.Write("Enter PIN: ");
            string read_PIN = Console.ReadLine();
            Console.WriteLine();

            List<User> list = userManager.GetUsers();

            for (int i = 0; i <= numOfUsers; i++)
            {
                if (read_username == list[i].Username && read_PIN == list[i].PIN)
                {
                    readUsername = list[i].Username;

                    Console.WriteLine("Login successful!");
                    Console.WriteLine();

                    Console.WriteLine("================================");
                    Console.WriteLine("         YOUR ACCOUNT           ");
                    Console.WriteLine("================================");
                    Console.WriteLine();

                    Console.WriteLine("Account Holder: " + list[i].Username);
                    Console.WriteLine();

                    AccountObjectives();
                    return;
                }

                if (read_username != list[i].Username && read_PIN != list[i].PIN)
                {
                    Console.WriteLine("Account does not exist");
                    Console.WriteLine();
                }
            }                              
        }

        private void AccountObjectives()
        {
            while (isLoggedIn)
            {
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Transfer Money");
                Console.WriteLine("5. Transaction History");
                Console.WriteLine("6. Logout");
                Console.WriteLine();

                Console.Write("Choose an option: ");
                string optionSelected = Console.ReadLine();
                Console.WriteLine();

                switch (optionSelected)
                {
                    case "1":
                        CheckBalance();
                        break;
                    case "2":
                        DepositMoney();
                        break;
                    case "3":
                        WithdrawMoney();
                        break;
                    case "4":
                        TransferMoney();
                        break;
                    case "5":
                        TransactionHistory();
                        break;
                    case "6":
                        Console.WriteLine("You're logged out!");
                        Console.WriteLine();
                        isLoggedIn = false;
                        break;
                    default:
                        break;
                }
            }
        }

        private void CheckBalance()
        {
            List<User> list = userManager.GetUsers();

            for (int i = 0; i < numOfUsers; i++)
            {
                if (readUsername == list[i].Username)
                {
                    Console.WriteLine("Available Balance: " + list[i].AvailableBalance + " " + "SEK");
                    Console.WriteLine();
                }
            }
        }

        private void DepositMoney()
        {
            Console.Write("Enter amount: ");
            string readAmount = Console.ReadLine();
            Console.WriteLine();

            int newBalance = int.Parse(readAmount);

            Deposit deposit = new Deposit(newBalance);

            TransactionType transactionType = new TransactionType(deposit);

            List<User> list = userManager.GetUsers();

            for (int i = 0; i < numOfUsers; i++)
            {
                if (readUsername == list[i].Username)
                {
                    list[i].AvailableBalance += newBalance;
                    
                    listOfTransactions.Add(new Transaction() 
                    { 
                        User = list[i], 
                        Deposit = deposit, 
                        TransactionType = transactionType, 
                        AccountBalance = list[i].AvailableBalance, 
                        SourceAccount = list[i].Username 
                    });
                }                
            }

            Console.WriteLine("Deposit successfull :)");
            Console.WriteLine();
        }

        private void WithdrawMoney()
        {
            Console.Write("Enter amount: ");
            string readAmount = Console.ReadLine();
            Console.WriteLine();

            int newBalance = int.Parse(readAmount);

            Withdrawal withdrawal = new Withdrawal(newBalance);

            TransactionType transactionType = new TransactionType(withdrawal);

            List<User> list = userManager.GetUsers();

            for (int i = 0; i < numOfUsers; i++)
            {
                if (readUsername == list[i].Username)
                {
                    list[i].AvailableBalance -= newBalance;

                    listOfTransactions.Add(new Transaction() 
                    { 
                        User = list[i],
                        Withdrawal = withdrawal, 
                        TransactionType = transactionType, 
                        AccountBalance = list[i].AvailableBalance, 
                        SourceAccount = list[i].Username
                    });
                }
            }

            Console.WriteLine("Withdraw successfull :)");
            Console.WriteLine();
        }

        private void TransferMoney()
        {
            Console.Write("From account: ");
            string sender = Console.ReadLine();
            Console.WriteLine();

            Console.Write("To recipient: ");
            string receiver = Console.ReadLine();
            Console.WriteLine();

            Console.Write("Amount: ");
            string readAmount = Console.ReadLine();
            Console.WriteLine();

            int amount = int.Parse(readAmount);

            TransferMoney transferMoney = new TransferMoney(sender, receiver, amount);

            TransactionType transactionType = new TransactionType(transferMoney);

            List<User> list = userManager.GetUsers();

            for (int i = 0; i < numOfUsers; i++)
            {
                if (readUsername == list[i].Username)
                {
                    list[i].TransferMny = transferMoney;
                    list[i].TransactionType = transactionType;
                }

                if (receiver == list[i].Username)
                {
                    list[i].TransferMny = transferMoney;
                }

                bool checkAccount = sender == list[i].Username;
                bool checkRecipient = receiver == list[i].Username;

                if (checkAccount)
                {
                    if (listOfTransactions[i].AccountBalance != 0)
                    {
                        list[i].AvailableBalance -= amount;

                        listOfTransactions.Add(new Transaction()
                        {
                            User = list[i],
                            TransferMoney = transferMoney,
                            TransactionType = transactionType,
                            AccountBalance = list[i].AvailableBalance,
                            SourceAccount = list[i].Username
                        });

                        Console.WriteLine("Transfer successfull :)");
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Unable to transfer money due to insufficient amount");
                        Console.WriteLine();
                    }
                }

                if (checkRecipient)
                {
                    list[i].AvailableBalance += amount;

                    listOfTransactions.Add(new Transaction()
                    {
                        User = list[i],
                        TransferMoney = transferMoney,
                        TransactionType = transactionType,
                        AccountBalance = list[i].AvailableBalance,
                        SourceAccount = list[i].Username
                    });
                }                
            }
        }

        private void TransactionHistory()
        {
            List<User> list = userManager.GetUsers();

            var table = new ConsoleTable("Transaction Type", "Sender", "Receiver", "Amount Transferred", "Source Account", "Amount deposited", "Amount Withdrawn", "Available Amount");

            for (int i = 0; i < listOfTransactions.Count; i++)
            {
                int j = 0;

                if (readUsername == listOfTransactions[i].User.Username)
                {                    
                    table.AddRow(
                        listOfTransactions[i].TransactionType.TypeofTransaction,
                        listOfTransactions[i].TransferMoney.AccountSender,
                        listOfTransactions[i].TransferMoney.AccountReceiver,
                        listOfTransactions[i].TransferMoney.AmountTransferred + " " + "SEK",
                        listOfTransactions[i].SourceAccount,
                        listOfTransactions[i].Deposit.DepositAmount + " " + "SEK",
                        listOfTransactions[i].Withdrawal.WithdrawalAmount + " " + "SEK",
                        listOfTransactions[i].AccountBalance + " " + "SEK"
                    );
                }
            }
            table.Write(Format.MarkDown);
        }
    }
}