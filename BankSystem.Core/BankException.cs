using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core
{
    public abstract class BankException : Exception
    {
        protected BankException(string message) : base(message) 
        {

        }
        protected BankException(string message, Exception innerException) : base(message, innerException)
        {

        }
    }
}
