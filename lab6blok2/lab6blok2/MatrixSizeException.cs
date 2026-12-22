using System;

namespace lab6blok2
{
    public class MatrixSizeException : ArgumentException
    {
        public int Rows { get; }
        public int Columns { get; }

        public MatrixSizeException(int rows, int columns) : base("Розмірність матриці повинна бути більшою за 0")
        {
            Rows = rows;
            Columns = columns;
        }
    }
}
