using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core
{
    public class Employee : Person
    {
        private string? position;
        public string Position
        {
            get => position ?? "";
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Stanowisko nie moze byc puste", nameof(Position));
                position = value;
            }
        }
        public override string Role => "Pracownik";
        public Employee(string firstName, string lastName, string pesel, string position) : base(firstName, lastName, pesel)
        {
            Position = position;
        }
        public void ChangePosition(string newPosition)
        {
            Position = newPosition;
        }
    }
}
