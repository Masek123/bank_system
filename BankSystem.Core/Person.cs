using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core
{
    public abstract class Person
    {
        private string? firstName;
        private string? lastName;
        private string? pesel;
        public int Id { get; private set; }
        public string FirstName
        {
            get => firstName ?? "";
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Imie nie moze byc puste.", nameof(firstName));
                firstName = value;
            }
        }
        public string LastName
        {
            get => lastName ?? "";
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwisko nie moze byc puste.", nameof(lastName));
                lastName = value;
            }
        }
        public string Pesel
        {
            get => pesel ?? "";
            private set
            {
                if (value is null)
                    throw new ArgumentException("Pesel nie moze byc nullem", nameof(pesel));
                if (value.Length != 11)
                    throw new ArgumentException("Pesel musi zawierać 11 cyfr", nameof(pesel));
                if (!value.All(char.IsAsciiDigit))
                    throw new ArgumentException("Pesel musi skladac sie z samych cyfr", nameof(pesel));
                pesel = value;
            }
        }
        public string FullName { get => FirstName + " " + LastName; }
        public abstract string Role { get; }

        protected Person(string firstName, string lastName, string pesel)
        {
            FirstName = firstName;
            LastName = lastName;
            Pesel = pesel;
        }
    }
}
