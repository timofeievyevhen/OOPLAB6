using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    class Statistics
    {
        private long sum;
        private int count;

        public void Add(int value)
        {
            sum += value;
            count++;
        }

        public decimal Average()
        {
            return (decimal)sum / count;
        }
    }
}
