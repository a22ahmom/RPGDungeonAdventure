using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class User
    {
        private string username;
        private string pin;
        //private Balance currentBalance; // = new Balance(deposit); // = new Balance(null, withdrawal);
        private TransferMoney transferMny = new TransferMoney(null, null, 0);
        private Deposit deposit = new Deposit(null, 0);
        private Withdrawal withdrawal = new Withdrawal(null, 0);
        private TransactionType transactionType;

        public User(string username, string pin, Balance balance = null, TransferMoney transferMoney = null, Deposit deposit = null, Withdrawal withdrawal = null)
        {
            this.username = username;
            this.pin = pin;
        }

        public string Username
        {
            get
            {
                return username;
            }
            set
            {
                username = value;
            }
        }

        public string PIN
        {
            get
            {
                return pin;
            }
            set
            {
                pin = value;
            }
        }

        //public Balance CurrentBalance
        //{
        //    get
        //    {
        //        return currentBalance;
        //    }
        //    set
        //    {
        //        currentBalance = value;
        //    }
        //}

        public TransferMoney TransferMny
        {
            get
            {
                return transferMny;
            }
            set
            {
                transferMny = value;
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
    }
}
