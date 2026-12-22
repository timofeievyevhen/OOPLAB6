using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    class FileProcessor
    {
        private readonly NumberFileReader reader = new NumberFileReader();
        private readonly ReportFiles reports;
        private readonly Statistics statistics;

        public FileProcessor(ReportFiles reports, Statistics statistics)
        {
            this.reports = reports;
            this.statistics = statistics;
        }

        public void Process(string fileName)
        {
            try
            {
                NumberPair pair = reader.Read(fileName);
                statistics.Add(pair.Multiply());
            }
            catch (FileNotFoundException)
            {
                reports.AddMissing(fileName);
            }
            catch (BadDataException)
            {
                reports.AddBadData(fileName);
            }
            catch (OverflowException) 
            {
                reports.AddOverflow(fileName);
            }
            catch (UnauthorizedAccessException)
            {
                reports.AddBadData(fileName);
            }
            catch (IOException)
            {
                reports.AddBadData(fileName);
            }
        }
    }
}
