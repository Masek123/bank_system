using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core
{
    public class Customer : Person
    {
        private List<Account> accounts = new();
        private decimal monthlyIncome;
        public IReadOnlyList<Account> Accounts { get => accounts; }
        public decimal MonthlyIncome
        {
            get => monthlyIncome;
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(monthlyIncome), "Wartosc nie moze byc ujemna");
                monthlyIncome = value;
            }
        }
        public override string Role => "Klient";
        public decimal TotalBalance => Accounts.Sum(x => x.Balance);

        public Customer(string firstName, string lastName, string pesel, decimal monthlyIncome) : base(firstName, lastName, pesel)
        {
            MonthlyIncome = monthlyIncome;
        }
        public void ChangeIncome(decimal newIncome)
        {
            MonthlyIncome = newIncome;
        }
        public void AddAccount(Account account)
        {
            if(account is null)
                throw new ArgumentNullException(nameof(account), "Konto jest nullem");
            if (account.Owner != this)
                throw new ArgumentException("Ten klient nie jest wlascicielem tego konta", nameof(account));
            if (accounts.Contains(account))
                throw new ArgumentException("Konto jest juz na liscie", nameof(account));
            accounts.Add(account);
        }
    }
}
