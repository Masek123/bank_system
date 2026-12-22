using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core
{
    public abstract class Account
    {
        private string? iban;
        public int Id { get; private set; }
        public string Iban
        {
            get => iban ?? "";
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Iban nie moze byc nullem", nameof(iban));
                iban = value;
            }
        }
        public decimal Balance { get; private set;  }
        public bool IsBlocked { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public int OwnerId {  get; private set; }
        public Customer Owner { get; private set; } = null!;

        protected Account(string iban, Customer owner)
        {
            Iban = iban;
            if(owner is null)
                throw new ArgumentNullException(nameof(owner), "Wlasciciel nie moze byc pustym obiektem");
            Owner = owner;
            CreatedAt = DateTime.Now;
        }
        protected Account(string iban)
        {
            Iban = iban;
            CreatedAt = DateTime.Now;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Kwota musi byc dodatnia");
            if (IsBlocked)
                throw new InvalidOperationException("Konto jest zablokowane");
            Balance += amount;
        }
        public void Block()
        {
            IsBlocked = true;
        }
        public void Unblock()
        {
            IsBlocked = false;
        }
        protected abstract void ValidateWithdrawal(decimal amount);
        protected virtual void OnWithdrawn(decimal amount)
        {

        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Kwota musi byc dodatnia");
            if (IsBlocked)
                throw new InvalidOperationException("Konto jest zablokowane");
            ValidateWithdrawal(amount);
            Balance -= amount;
            OnWithdrawn(amount);
        }
    }
}
