using System;
using System.Collections.Generic;
using System.Text;

namespace BankAppPractice
{
    public  class SavingsAccount: BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount (string owner, decimal insterestRate) :  base (owner) {
            InterestRate = insterestRate;
        }

        public override void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than zero.");

            if (amount > 1000)
                throw new ArgumentException("Deposit amount cannot exceed 1000.");

            decimal interestAmount = amount * InterestRate / 100;
            Amount += amount + interestAmount;
        }



    }
}
