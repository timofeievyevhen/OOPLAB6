using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace lab6blok2
{
    public class TTriangle
    {
        protected double a;
        protected double b;
        protected double c;

        public TTriangle(double a, double b, double c)
        {
            check(a, b, c);

            this.a = a;
            this.b = b;
            this.c = c;
        }

        protected static bool isTriangle(double sideA, double sideB, double sideC)
        {
            return sideA > 0 && sideB > 0 && sideC > 0 && (sideA + sideB > sideC) && (sideA + sideC > sideB) && (sideB + sideC > sideA);
        }


        private static void check(double sideA, double sideB, double sideC)
        {
            double min = Math.Min(sideA, Math.Min(sideB, sideC));
            if (min <= 0)
            {
                throw new InvalidSizeException("Сторони повинні бути більшими за 0", min);
            }
            if (!isTriangle(sideA, sideB, sideC))
            {
                throw new TriangleNotExistsException(sideA, sideB, sideC);
            }
        }

        public double getA()
        {
            return a;
        }
        public double getB()
        {
            return b;
        }
        public double getC()
        {
            return c;
        }

        public void setA(double newA)
        {
            check(newA, b, c);
            a = newA;
        }

        public void setB(double newB)
        {
            check(a, newB, c);
            b = newB;
        }

        public void setC(double newC)
        {
            check(a, b, newC);
            c = newC;
        }
        public double getPerimeter()
        {
            return a + b + c;
        }

        public double getArea()
        {
            double p = getPerimeter() / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
    }
}
