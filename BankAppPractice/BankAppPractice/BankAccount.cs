using System;
using System.Collections.Generic;
using System.Text;

namespace BankAppPractice
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Amount { get; protected set; }

        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Amount = 0;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                MessageBox.Show("Deposit amount must be greater than zero.");
                return;
            }

            if (amount > 1000)
            {
                MessageBox.Show("Deposit amount cannot exceed 1000.");
                return;

            }
            Amount += amount;
        }

        public  void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                MessageBox.Show("Withdrawal amount must be greater than zero.");
                return;
            }
            if (amount > Amount)
            {
                MessageBox.Show("Insufficient funds for this withdrawal.");
                return;
            }
            Amount -= amount;
        }
    }
}
