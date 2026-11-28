using System;
using System.Collections.Generic;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class Withdrawal
    {
        private int withdrawalAmount = 0;

        public Withdrawal(int withdrawalAmt)
        {
            this.withdrawalAmount = withdrawalAmt;
        }

        public int WithdrawalAmount
        {
            get
            {
                return withdrawalAmount;
            }
            set
            {
                withdrawalAmount = value;
            }
        }
    }
}
