using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    class ReportFiles : IDisposable
    {
        private readonly StreamWriter noFile;
        private readonly StreamWriter badData;
        private readonly StreamWriter overflow;

        public ReportFiles()
        {
            noFile = new StreamWriter("no_file.txt", false);
            badData = new StreamWriter("bad_data.txt", false);
            overflow = new StreamWriter("overflow.txt", false);
        }

        public void AddMissing(string fileName)
        {
            noFile.WriteLine(fileName);
        }
        public void AddBadData(string fileName)
        {
            badData.WriteLine(fileName);
        }
        public void AddOverflow(string fileName)
        {
            overflow.WriteLine(fileName);
        }

        public void Dispose()
        {
            noFile.Dispose();
            badData.Dispose();
            overflow.Dispose();
        }
    }
}
