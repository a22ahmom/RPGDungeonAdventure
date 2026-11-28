using System;
using System.Collections.Generic;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class TransactionType
    {
        private string typeofTransaction = "";
        public TransactionType(Deposit transactionType)
        {
            this.typeofTransaction = "deposit";
        }

        public TransactionType(Withdrawal transactionType)
        {
            this.typeofTransaction = "withdrawal";
        }

        public TransactionType(TransferMoney transactionType)
        {
            this.typeofTransaction = "transfer";
        }

        public string TypeofTransaction
        {
            get
            {
                return typeofTransaction;
            }
            set
            {
                typeofTransaction = value;
            }
        }
    }
}