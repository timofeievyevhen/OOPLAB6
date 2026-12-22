using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    class NumberPair
    {
        private readonly int first;
        private readonly int second;

        public NumberPair(int first, int second)
        {
            this.first = first;
            this.second = second;
        }

        public int Multiply()
        {
            return checked(first * second);
        }
    }
}
