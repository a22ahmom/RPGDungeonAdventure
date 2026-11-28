using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class User
    {
        private string username = "";
        private string pin = "";
        private TransferMoney transferMny = new TransferMoney(null, null, 0);
        private TransactionType transactionType;
        private int availableBalance = 0;

        public User(string username, string pin, TransferMoney transferMoney = null, Deposit deposit = null, Withdrawal withdrawal = null)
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

        public int AvailableBalance
        {
            get
            {
                return availableBalance;
            }
            set
            {
                availableBalance = value;
            }
        }
    }
}
