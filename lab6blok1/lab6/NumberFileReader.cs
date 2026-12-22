using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    class NumberFileReader
    {
        public NumberPair Read(string fileName)
        {
            using (StreamReader reader = new StreamReader(fileName))
            {
                try
                {
                    int first = ParseLine(reader.ReadLine());
                    int second = ParseLine(reader.ReadLine());
                    return new NumberPair(first, second);
                }
                catch (ArgumentNullException e)
                {
                    throw new BadDataException("У файлі менше двох рядків", e);
                }
                catch (FormatException e) 
                {
                    throw new BadDataException("Рядок не є цілим числом", e);
                }
                catch (OverflowException e)
                {
                    throw new BadDataException("Число не вміщується в int", e);
                }
            }
        }

        private int ParseLine(string? line)
        {
            return int.Parse(line!, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}
