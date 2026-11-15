using System;
using System.Collections.Generic;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class Transaction
    {
        private User user;
        private Deposit deposit = new Deposit(null, 0);
        private Withdrawal withdrawal = new Withdrawal(null, 0);
        private TransferMoney transferMoney = new TransferMoney(null, null, 0);
        private TransactionType transactionType;
        //private Balance accountBalance;//  = new Balance();
        private static int accountBalance = 0;

        private static List<int> balanceValues = new List<int>();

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

        public List<int> BalanceValues
        {
            get
            {
                return balanceValues;
            }
            set
            {
                balanceValues = value;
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

        public int AccountBalance
        {
            get
            {
                return accountBalance;
            }
            set
            {
                for (int i = balanceValues.Count; i <= balanceValues.Count;)
                {
                    if (transactionType.TypeofTransaction == "deposit")
                    {
                        accountBalance += value;
                        balanceValues.Add(accountBalance);
                    }

                    if (transactionType.TypeofTransaction == "withdrawal")
                    {
                        accountBalance -= value;

                        balanceValues.Add(accountBalance);
                                              
                    }

                    return;
                }
            }
        }
    }
}