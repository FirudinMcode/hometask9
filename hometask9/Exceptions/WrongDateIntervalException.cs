using System;

namespace hometask9.Exceptions
{
    public class WrongDateIntervalException : Exception
    {
        public WrongDateIntervalException(string message) : base(message)
        {
        }
    }
}
