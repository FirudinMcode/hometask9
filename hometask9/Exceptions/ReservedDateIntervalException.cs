using System;

namespace hometask9.Exceptions
{
    public class ReservedDateIntervalException : Exception
    {
        public ReservedDateIntervalException(string message) : base(message)
        {
        }
    }
}
