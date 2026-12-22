using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core
{
    public class SavingsAccount : Account
    {
        private const int MaxFreeWithdrawals = 3;
        private decimal interestRate;
        public decimal InterestRate // 0.05 = 5%
        {
            get => interestRate;
            private set
            {
                if(value < 0 || value > 1)
                    throw new ArgumentOutOfRangeException(nameof(InterestRate), "Stopa procentowa musi byc liczba z zakresu od 0 do 1"); 
                interestRate = value;
            }
        }
        public int FreeWithdrawalsLeft { get; private set; }
        public SavingsAccount(string iban, Customer owner, decimal interestRate) : base(iban, owner)
        {
            InterestRate = interestRate;
            FreeWithdrawalsLeft = MaxFreeWithdrawals;
        }
        protected SavingsAccount(string iban,  decimal interestRate) : base(iban)
        {
            InterestRate = interestRate;
            FreeWithdrawalsLeft = MaxFreeWithdrawals;
        }

        protected override void ValidateWithdrawal(decimal amount)
        {
            if (amount > Balance)
                throw new InvalidOperationException("Brak wystarczajacych srodkow na koncie");
        }
    }
}
