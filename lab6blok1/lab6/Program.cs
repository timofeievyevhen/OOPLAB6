using System.Text;

namespace lab6
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            ReportFiles reports;
            try
            {
                reports = new ReportFiles();
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine("Не вдалося створити звітний файл: " + e.Message);
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine("Не вдалося створити звітний файл: " + e.Message);
                return;
            }

            Statistics statistics = new Statistics();

            try
            {
                FileProcessor processor = new FileProcessor(reports, statistics);

                for (int number = 10; number <= 29; number++)
                {
                    processor.Process(number + ".txt");
                }
            }
            finally
            {
                reports.Dispose();
            }

            try
            {
                Console.WriteLine("Середнє арифметичне добутків: " + statistics.Average());
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Не вдалося обчислити жодного добутку.");
            }
        }
    }
}
