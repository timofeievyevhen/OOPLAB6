using System;

namespace lab6blok2
{
    public class TriangleNotExistsException : GeometryException
    {
        public TriangleNotExistsException(double a, double b, double c) : base("Трикутника з такими сторонами не існує") { }
    }
}
