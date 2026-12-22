using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core
{
    public class CheckingAccount : Account
    {
        private decimal overdraftLimit;
        private decimal dailyLimit;
        public decimal OverdraftLimit
        {
            get => overdraftLimit;
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(OverdraftLimit), "Limit debetu nie moze byc mniejszy niz 0");
                overdraftLimit = value;
            }
        }
        public decimal DailyLimit
        {
            get => dailyLimit;
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(DailyLimit), "Limit dzienny nie moze byc mniejszy niz 0");
                dailyLimit = value;
            }
        }
        public decimal WithdrawnToday { get; private set; }
        public DateTime LastWithdrawalDate { get; private set; }
        public CheckingAccount(string iban, Customer owner, decimal overdraftLimit, decimal dailyLimit) : base(iban, owner)
        {
            OverdraftLimit = overdraftLimit;
            DailyLimit = dailyLimit;
        }
        protected CheckingAccount(string iban, decimal overdraftLimit, decimal dailyLimit) : base(iban)
        {
            OverdraftLimit = overdraftLimit;
            DailyLimit = dailyLimit;
        }
        protected override void ValidateWithdrawal(decimal amount)
        {
            if (amount > Balance + OverdraftLimit)
                throw new InvalidOperationException("Przekroczono dostepny debet");
        }
    }
}
