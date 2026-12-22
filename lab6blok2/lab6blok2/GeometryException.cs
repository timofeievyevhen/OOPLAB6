using System;

namespace lab6blok2
{
    public class GeometryException : ArgumentException
    {
        public GeometryException(string message) : base(message) { }
    }
}
