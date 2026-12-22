using System;

namespace lab6blok2
{
    public class InvalidSizeException : GeometryException
    {
        public double Value { get; }

        public InvalidSizeException(string message, double value) : base(message)
        {
            Value = value;
        }
    }
}
