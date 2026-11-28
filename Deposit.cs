using System;
using System.Collections.Generic;
using System.Text;

namespace RPGDungeonAdventure
{
    internal class Deposit
    {
        private int depositAmount = 0;

        public Deposit(int depositAmt)
        {
            this.depositAmount = depositAmt;
        }

        public int DepositAmount
        {
            get
            {
                return depositAmount;
            }
            set
            {
                depositAmount = value;
            }
        }
    }
}
