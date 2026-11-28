using System;
using System.Collections.Generic;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class Transaction
    {
        private User user;
        private Deposit deposit = new Deposit(0);
        private Withdrawal withdrawal = new Withdrawal(0);
        private TransferMoney transferMoney = new TransferMoney(null, null, 0);
        private TransactionType transactionType;
        private static string sourceAccount = "";
        private int accountBalance = 0;

        public int AccountBalance
        {
            get
            {
                return accountBalance;
            }
            set
            {
                accountBalance = value;
            }
        }
        public User User
        {
            get
            {
                return user;
            }
            set
            {
                user = value;
            }
        }
        public Deposit Deposit
        {
            get
            {
                return deposit;
            }
            set
            {
                deposit = value;
            }
        }

        public Withdrawal Withdrawal
        {
            get
            {
                return withdrawal;
            }
            set
            {
                withdrawal = value;
            }
        }

        public TransferMoney TransferMoney
        {
            get
            {
                return transferMoney;
            }
            set
            {
                transferMoney = value;
            }
        }

        public TransactionType TransactionType
        {
            get
            {
                return transactionType;
            }
            set
            {
                transactionType = value;
            }
        }

        public string SourceAccount
        {
            get
            {
                return sourceAccount;
            }
            set
            {
                sourceAccount = value;
            }
        }
    }
}